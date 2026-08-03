using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class PosViewModel : ViewModelBase
{
    private readonly IProductService? _productService;
    private readonly IOrderService? _orderService;
    private readonly ICustomerService? _customerService;
    private readonly IHardwareService? _hardwareService;
    private readonly ISettingsService? _settingsService;
    private readonly ITaxService? _taxService;
    private readonly IPromotionService? _promotionService;

    [ObservableProperty]
    public partial ObservableCollection<OrderItem> CartItems { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<Product> AvailableProducts { get; set; } = new();

    [ObservableProperty]
    public partial string BarcodeSearch { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal DiscountAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal PromotionalSavings { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal TotalTaxAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial string SelectedPaymentMethod { get; set; } = "Cash";

    [ObservableProperty]
    public partial string CustomerPhoneSearch { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Customer? SelectedCustomer { get; set; }

    [ObservableProperty]
    public partial decimal PointsToRedeem { get; set; } = 0m;

    public ObservableCollection<string> PaymentMethods { get; } = new() { "Cash", "Card" };

    public decimal SubTotalAmount => CartItems.Sum(x => x.Subtotal);
    public decimal TotalAmount => SubTotalAmount + TotalTaxAmount - DiscountAmount - PointsToRedeem;

    public PosViewModel(IProductService productService, IOrderService orderService, ICustomerService customerService, IHardwareService hardwareService, ISettingsService settingsService, ITaxService taxService, IPromotionService promotionService)
    {
        _productService = productService;
        _orderService = orderService;
        _customerService = customerService;
        _hardwareService = hardwareService;
        _settingsService = settingsService;
        _taxService = taxService;
        _promotionService = promotionService;
        _ = LoadProductsAsync();
    }

    // Default constructor for XAML designer preview
    public PosViewModel() { }

    private async Task LoadProductsAsync()
    {
        if (_productService == null) return;
        var products = await _productService.GetAllProductsAsync();
        AvailableProducts = new ObservableCollection<Product>(products);
    }

    [RelayCommand]
    private async Task ScanBarcodeAsync()
    {
        if (string.IsNullOrWhiteSpace(BarcodeSearch) || _productService == null) return;

        Product? product = null;
        decimal parsedQuantity = 1m;

        // Check for price/weight embedded barcode (e.g. 21 + 5 digit code + 5 digit weight/price + 1 checksum = 13 digits)
        if (BarcodeSearch.Length == 13 && BarcodeSearch.StartsWith("21"))
        {
            var itemCode = BarcodeSearch.Substring(2, 5);
            var weightOrPriceString = BarcodeSearch.Substring(7, 5);
            
            product = await _productService.GetProductByBarcodeAsync(itemCode);
            if (product != null && int.TryParse(weightOrPriceString, out int weightGrams))
            {
                // Convert grams to kg (assuming standard unit of measure for scales is kg)
                parsedQuantity = weightGrams / 1000m;
            }
        }
        else
        {
            product = await _productService.GetProductByBarcodeAsync(BarcodeSearch);
        }
        
        if (product != null)
        {
            AddToCartWithQuantity(product, parsedQuantity);
        }

        BarcodeSearch = string.Empty;
    }

    [RelayCommand]
    private void AddToCart(Product product)
    {
        AddToCartWithQuantity(product, 1m);
    }

    private void AddToCartWithQuantity(Product product, decimal quantity)
    {
        if (product == null) return;

        decimal currentPrice = (SelectedCustomer?.CustomerType == "Wholesale") ? product.WholesalePrice : product.Price;

        var existingItem = CartItems.FirstOrDefault(x => x.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            existingItem.UnitPrice = currentPrice;
            var index = CartItems.IndexOf(existingItem);
            CartItems[index] = existingItem;
        }
        else
        {
            CartItems.Add(new OrderItem
            {
                Product = product,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = currentPrice
            });
        }
        _ = RefreshTotalsAsync();
    }
    
    partial void OnDiscountAmountChanged(decimal value)
    {
        _ = RefreshTotalsAsync();
    }

    partial void OnPointsToRedeemChanged(decimal value)
    {
        if (SelectedCustomer != null && value > SelectedCustomer.LoyaltyPoints)
        {
            PointsToRedeem = SelectedCustomer.LoyaltyPoints; // Cap at max points
        }
        else if (value > SubTotalAmount + TotalTaxAmount - DiscountAmount)
        {
            PointsToRedeem = SubTotalAmount + TotalTaxAmount - DiscountAmount; // Cap at total amount
        }
        else
        {
            _ = RefreshTotalsAsync();
        }
    }

    private async Task RefreshTotalsAsync()
    {
        decimal totalTax = 0m;
        decimal totalPromo = 0m;

        foreach (var item in CartItems.ToList())
        {
            if (item.Product != null)
            {
                if (_promotionService != null)
                {
                    item.DiscountAmount = await _promotionService.CalculateDiscountAsync(item);
                    totalPromo += item.DiscountAmount;
                }
                
                if (_taxService != null)
                {
                    item.TaxAmount = await _taxService.CalculateTaxAmountAsync(item.Product, item.Quantity, item.UnitPrice);
                    totalTax += item.TaxAmount;
                }
                
                var index = CartItems.IndexOf(item);
                if (index >= 0)
                {
                    CartItems[index] = item; // Trigger UI update for subtotal if needed
                }
            }
        }

        PromotionalSavings = totalPromo;
        TotalTaxAmount = totalTax;

        OnPropertyChanged(nameof(SubTotalAmount));
        OnPropertyChanged(nameof(TotalAmount));
    }

    [RelayCommand]
    private async Task CheckoutAsync()
    {
        if (!CartItems.Any() || _orderService == null) return;

        decimal pointsEarned = TotalAmount * 0.05m; // 5% back in points

        var order = new Order
        {
            TotalAmount = TotalAmount,
            TotalTaxAmount = TotalTaxAmount,
            DiscountAmount = DiscountAmount + PointsToRedeem + PromotionalSavings,
            PaymentMethod = SelectedPaymentMethod,
            OrderItems = CartItems.ToList(),
            CustomerId = SelectedCustomer?.Id,
            LoyaltyPointsEarned = SelectedCustomer != null ? pointsEarned : 0,
            LoyaltyPointsUsed = PointsToRedeem
        };

        await _orderService.CreateOrderAsync(order);

        // Hardware Integrations
        if (_hardwareService != null && _settingsService != null)
        {
            var config = await _settingsService.LoadSettingsAsync();
            
            if (SelectedPaymentMethod == "Cash")
            {
                await _hardwareService.OpenCashDrawerAsync(config);
            }
            
            await _hardwareService.PrintReceiptAsync(order, config);
        }

        // Update customer points
        if (SelectedCustomer != null && _customerService != null)
        {
            SelectedCustomer.LoyaltyPoints += pointsEarned;
            SelectedCustomer.LoyaltyPoints -= PointsToRedeem;
            await _customerService.UpdateCustomerAsync(SelectedCustomer);
        }

        ClearCart();
    }

    [RelayCommand]
    private async Task SearchCustomerAsync()
    {
        if (_customerService == null || string.IsNullOrWhiteSpace(CustomerPhoneSearch)) return;
        SelectedCustomer = await _customerService.GetCustomerByPhoneAsync(CustomerPhoneSearch);
        
        // Refresh prices based on customer type (Retail/Wholesale)
        if (SelectedCustomer != null)
        {
            foreach (var item in CartItems.ToList())
            {
                if (item.Product != null)
                {
                    item.UnitPrice = (SelectedCustomer.CustomerType == "Wholesale") ? item.Product.WholesalePrice : item.Product.Price;
                }
            }
            _ = RefreshTotalsAsync();
        }
    }

    [RelayCommand]
    private void ClearCart()
    {
        CartItems.Clear();
        DiscountAmount = 0m;
        SelectedPaymentMethod = "Cash";
        SelectedCustomer = null;
        CustomerPhoneSearch = string.Empty;
        PointsToRedeem = 0m;
        PromotionalSavings = 0m;
        TotalTaxAmount = 0m;
        _ = RefreshTotalsAsync();
    }
}
