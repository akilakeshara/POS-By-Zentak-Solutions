using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IOrderService? _orderService;
    private readonly IProductService? _productService;

    [ObservableProperty]
    public partial decimal TodaySales { get; set; } = 0m;

    [ObservableProperty]
    public partial int TodayOrdersCount { get; set; } = 0;

    [ObservableProperty]
    public partial int TotalProductsCount { get; set; } = 0;

    [ObservableProperty]
    public partial ObservableCollection<Order> RecentOrders { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<Product> LowStockProducts { get; set; } = new();

    [ObservableProperty]
    public partial DateTimeOffset StartDate { get; set; } = DateTimeOffset.Now.AddDays(-7);

    [ObservableProperty]
    public partial DateTimeOffset EndDate { get; set; } = DateTimeOffset.Now;

    public DashboardViewModel(IOrderService orderService, IProductService productService)
    {
        _orderService = orderService;
        _productService = productService;
        _ = LoadMetricsAsync();
    }

    public DashboardViewModel() { }

    [RelayCommand]
    private async Task FilterAsync()
    {
        await LoadMetricsAsync();
    }

    private async Task LoadMetricsAsync()
    {
        if (_orderService == null || _productService == null) return;

        var allOrders = await _orderService.GetAllOrdersAsync();
        var allProducts = await _productService.GetAllProductsAsync();

        var filteredOrders = allOrders.Where(o => o.OrderDate.Date >= StartDate.Date && o.OrderDate.Date <= EndDate.Date).ToList();

        TodaySales = filteredOrders.Sum(o => o.TotalAmount);
        TodayOrdersCount = filteredOrders.Count;
        TotalProductsCount = allProducts.Count();

        RecentOrders = new ObservableCollection<Order>(filteredOrders.Take(10));
        
        var lowStock = allProducts.Where(p => p.StockQuantity < 10).OrderBy(p => p.StockQuantity);
        LowStockProducts = new ObservableCollection<Product>(lowStock);
    }

    [RelayCommand]
    private async Task ExportCsvAsync(Avalonia.Controls.Control parentControl)
    {
        if (_orderService == null || parentControl == null) return;

        var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(parentControl);
        if (topLevel == null) return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Export Sales Data",
            DefaultExtension = "csv",
            SuggestedFileName = $"Sales_Report_{StartDate.Date:yyyyMMdd}_to_{EndDate.Date:yyyyMMdd}.csv",
            FileTypeChoices = new[] { new Avalonia.Platform.Storage.FilePickerFileType("CSV Document") { Patterns = new[] { "*.csv" } } }
        });

        if (file != null)
        {
            var allOrders = await _orderService.GetAllOrdersAsync();
            var filteredOrders = allOrders.Where(o => o.OrderDate.Date >= StartDate.Date && o.OrderDate.Date <= EndDate.Date).ToList();

            var csvContent = new System.Text.StringBuilder();
            csvContent.AppendLine("Order ID,Date,Payment Method,Total Amount,Discount,Points Earned,Points Used");
            
            foreach (var order in filteredOrders)
            {
                csvContent.AppendLine($"{order.Id},{order.OrderDate:yyyy-MM-dd HH:mm},{order.PaymentMethod},{order.TotalAmount},{order.DiscountAmount},{order.LoyaltyPointsEarned},{order.LoyaltyPointsUsed}");
            }

            using var stream = await file.OpenWriteAsync();
            using var writer = new System.IO.StreamWriter(stream);
            await writer.WriteAsync(csvContent.ToString());
        }
    }
}
