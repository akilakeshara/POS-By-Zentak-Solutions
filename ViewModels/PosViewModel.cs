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
    private readonly IUserService? _userService;

    [ObservableProperty]
    public partial bool IsManagerAuthRequired { get; set; } = false;

    [ObservableProperty]
    public partial string ManagerPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ManagerAuthErrorMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsResumeOrderDialogVisible { get; set; } = false;

    [ObservableProperty]
    public partial ObservableCollection<Order> HeldOrders { get; set; } = new();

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

    public bool IsSplitPaymentSelected => SelectedPaymentMethod == "Split";

    [ObservableProperty]
    public partial decimal CashPaymentAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal CardPaymentAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial string CustomerPhoneSearch { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Customer? SelectedCustomer { get; set; }

    [ObservableProperty]
    public partial decimal PointsToRedeem { get; set; } = 0m;

    public ObservableCollection<string> PaymentMethods { get; } = new() { "Cash", "Card", "Split" };

    public decimal SubTotalAmount => CartItems.Sum(x => x.Subtotal);
    public decimal TotalAmount => SubTotalAmount + TotalTaxAmount - DiscountAmount - PointsToRedeem;

    public PosViewModel(IProductService productService, IOrderService orderService, ICustomerService customerService, IHardwareService hardwareService, ISettingsService settingsService, ITaxService taxService, IPromotionService promotionService, IUserService userService)
    {
        _productService = productService;
        _orderService = orderService;
        _customerService = customerService;
        _hardwareService = hardwareService;
        _settingsService = settingsService;
        _taxService = taxService;
        _promotionService = promotionService;
        _userService = userService;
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
                ProductId = product.Id,
                Product = product,
                Quantity = quantity,
                UnitPrice = currentPrice,
                UnitCost = product.CostPrice
            });
        }
        _ = RefreshTotalsAsync();
    }
    
    private bool _isRevertingDiscount = false;

    partial void OnDiscountAmountChanged(decimal value)
    {
        if (_isRevertingDiscount) return;

        if (value > 0 && SubTotalAmount > 0 && value > SubTotalAmount * 0.05m)
        {
            if (_userService?.CurrentUser?.Role != "Admin")
            {
                _pendingAction = () => {
                    _isRevertingDiscount = true;
                    DiscountAmount = value; // Apply the authorized amount
                    _isRevertingDiscount = false;
                    _ = RefreshTotalsAsync();
                };
                
                _isRevertingDiscount = true;
                DiscountAmount = 0m; // Revert it until authorized
                _isRevertingDiscount = false;

                IsManagerAuthRequired = true;
                ManagerAuthErrorMessage = string.Empty;
                ManagerPassword = string.Empty;
                return;
            }
        }
        _ = RefreshTotalsAsync();
    }

    partial void OnSelectedPaymentMethodChanged(string value)
    {
        OnPropertyChanged(nameof(IsSplitPaymentSelected));
        if (value == "Split")
        {
            CashPaymentAmount = TotalAmount;
            CardPaymentAmount = 0m;
        }
    }

    partial void OnCashPaymentAmountChanged(decimal value)
    {
        if (SelectedPaymentMethod == "Split")
        {
            CardPaymentAmount = TotalAmount - value;
            if (CardPaymentAmount < 0) CardPaymentAmount = 0;
        }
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
            CashAmount = SelectedPaymentMethod == "Split" ? CashPaymentAmount : (SelectedPaymentMethod == "Cash" ? TotalAmount : 0),
            CardAmount = SelectedPaymentMethod == "Split" ? CardPaymentAmount : (SelectedPaymentMethod == "Card" ? TotalAmount : 0),
            Status = "Completed",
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
        CashPaymentAmount = 0m;
        CardPaymentAmount = 0m;
        _ = RefreshTotalsAsync();
    }

    [RelayCommand]
    private async Task RemoveItemAsync(OrderItem item)
    {
        if (item == null) return;
        
        if (_userService?.CurrentUser?.Role != "Admin")
        {
            _pendingAction = () => {
                CartItems.Remove(item);
                _ = RefreshTotalsAsync();
            };
            IsManagerAuthRequired = true;
            ManagerAuthErrorMessage = string.Empty;
            ManagerPassword = string.Empty;
        }
        else
        {
            CartItems.Remove(item);
            _ = RefreshTotalsAsync();
        }
    }

    private Action? _pendingAction;

    [RelayCommand]
    private void ClearCartWithAuth()
    {
        if (_userService?.CurrentUser?.Role != "Admin")
        {
            _pendingAction = () => ClearCart();
            IsManagerAuthRequired = true;
            ManagerAuthErrorMessage = string.Empty;
            ManagerPassword = string.Empty;
        }
        else
        {
            ClearCart();
        }
    }

    [RelayCommand]
    private async Task ConfirmManagerAuthAsync()
    {
        if (_userService == null) return;

        // In a real app we'd verify against a list of admins. For now, check if ANY admin has this password.
        // As a shortcut, since we have AuthenticateAsync, let's just authenticate 'admin' user.
        var admin = await _userService.AuthenticateAsync("admin", ManagerPassword);
        if (admin != null && admin.Role == "Admin")
        {
            IsManagerAuthRequired = false;
            _pendingAction?.Invoke();
            _pendingAction = null;
        }
        else
        {
            ManagerAuthErrorMessage = "Invalid Manager Password";
        }
    }

    [RelayCommand]
    private void CancelManagerAuth()
    {
        IsManagerAuthRequired = false;
        _pendingAction = null;
    }

    [RelayCommand]
    private async Task HoldCartAsync()
    {
        if (!CartItems.Any() || _orderService == null) return;

        var order = new Order
        {
            TotalAmount = TotalAmount,
            TotalTaxAmount = TotalTaxAmount,
            DiscountAmount = DiscountAmount + PromotionalSavings,
            PaymentMethod = "Cash", // Will be decided on resume
            Status = "Hold",
            OrderItems = CartItems.ToList(),
            CustomerId = SelectedCustomer?.Id
        };

        await _orderService.CreateOrderAsync(order);
        ClearCart();
    }

    [RelayCommand]
    private async Task ShowResumeCartAsync()
    {
        if (_orderService == null) return;
        
        // Fetch all orders with Status = "Hold"
        var orders = await _orderService.GetAllOrdersAsync();
        var holdOrders = orders.Where(o => o.Status == "Hold").ToList();
        
        HeldOrders = new ObservableCollection<Order>(holdOrders);
        IsResumeOrderDialogVisible = true;
    }

    [RelayCommand]
    private async Task ResumeOrderAsync(Order order)
    {
        if (order == null || _orderService == null) return;

        ClearCart();
        
        foreach(var item in order.OrderItems)
        {
            CartItems.Add(item);
        }

        if (order.CustomerId.HasValue && _customerService != null)
        {
            // Fetch customer
            var customers = await _customerService.GetAllCustomersAsync();
            SelectedCustomer = customers.FirstOrDefault(c => c.Id == order.CustomerId.Value);
            if (SelectedCustomer != null)
            {
                CustomerPhoneSearch = SelectedCustomer.PhoneNumber;
            }
        }

        DiscountAmount = order.DiscountAmount - PromotionalSavings; // rough estimation since promo will recalc
        _ = RefreshTotalsAsync();

        IsResumeOrderDialogVisible = false;

        order.Status = "Voided";
        await _orderService.UpdateOrderAsync(order);
    }
    
    [RelayCommand]
    private void CancelResumeCart()
    {
        IsResumeOrderDialogVisible = false;
    }
}
