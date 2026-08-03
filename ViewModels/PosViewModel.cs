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

    [ObservableProperty]
    public partial ObservableCollection<OrderItem> CartItems { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<Product> AvailableProducts { get; set; } = new();

    [ObservableProperty]
    public partial string BarcodeSearch { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal DiscountAmount { get; set; } = 0m;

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
    public decimal TotalAmount => SubTotalAmount - DiscountAmount - PointsToRedeem;

    public PosViewModel(IProductService productService, IOrderService orderService, ICustomerService customerService, IHardwareService hardwareService, ISettingsService settingsService)
    {
        _productService = productService;
        _orderService = orderService;
        _customerService = customerService;
        _hardwareService = hardwareService;
        _settingsService = settingsService;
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

        var existingItem = CartItems.FirstOrDefault(x => x.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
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
                UnitPrice = product.Price
            });
        }
        RefreshTotals();
    }
    
    partial void OnDiscountAmountChanged(decimal value)
    {
        RefreshTotals();
    }

    partial void OnPointsToRedeemChanged(decimal value)
    {
        if (SelectedCustomer != null && value > SelectedCustomer.LoyaltyPoints)
        {
            PointsToRedeem = SelectedCustomer.LoyaltyPoints; // Cap at max points
        }
        else if (value > SubTotalAmount - DiscountAmount)
        {
            PointsToRedeem = SubTotalAmount - DiscountAmount; // Cap at total amount
        }
        else
        {
            RefreshTotals();
        }
    }

    private void RefreshTotals()
    {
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
            DiscountAmount = DiscountAmount + PointsToRedeem,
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
        RefreshTotals();
    }
}
