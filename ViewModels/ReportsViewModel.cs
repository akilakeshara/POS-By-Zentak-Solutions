using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class ReportsViewModel : ViewModelBase
{
    private readonly IOrderService? _orderService;
    private readonly IUserService? _userService;

    [ObservableProperty]
    public partial DateTimeOffset StartDate { get; set; } = DateTimeOffset.Now;

    [ObservableProperty]
    public partial DateTimeOffset EndDate { get; set; } = DateTimeOffset.Now;

    // KPI Metrics
    [ObservableProperty]
    public partial decimal TotalRevenue { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal TotalCost { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal GrossProfit { get; set; } = 0m;

    [ObservableProperty]
    public partial string ProfitMargin { get; set; } = "0%";

    [ObservableProperty]
    public partial decimal TotalTaxCollected { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal CashSales { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal CardSales { get; set; } = 0m;

    [ObservableProperty]
    public partial ObservableCollection<CashierPerformance> CashierMetrics { get; set; } = new();

    public ReportsViewModel(IOrderService orderService, IUserService userService)
    {
        _orderService = orderService;
        _userService = userService;
        _ = LoadReportsAsync();
    }

    public ReportsViewModel() { }

    [RelayCommand]
    private async Task FilterAsync()
    {
        await LoadReportsAsync();
    }

    private async Task LoadReportsAsync()
    {
        if (_orderService == null || _userService == null) return;

        var allOrders = await _orderService.GetAllOrdersAsync();
        var allUsers = await _userService.GetAllUsersAsync();

        // Filter valid orders by date
        var filteredOrders = allOrders
            .Where(o => o.OrderDate.Date >= StartDate.Date && o.OrderDate.Date <= EndDate.Date && o.Status != "Voided")
            .ToList();

        // High Level KPIs
        TotalRevenue = filteredOrders.Sum(o => o.TotalAmount);
        TotalTaxCollected = filteredOrders.Sum(o => o.TotalTaxAmount);
        
        CashSales = filteredOrders.Sum(o => o.CashAmount);
        CardSales = filteredOrders.Sum(o => o.CardAmount);
        
        // Ensure legacy non-split orders are counted correctly
        CashSales += filteredOrders.Where(o => o.PaymentMethod == "Cash" && o.CashAmount == 0).Sum(o => o.TotalAmount);
        CardSales += filteredOrders.Where(o => o.PaymentMethod == "Card" && o.CardAmount == 0).Sum(o => o.TotalAmount);

        // Calculate Cost & Profit
        TotalCost = filteredOrders.SelectMany(o => o.OrderItems)
                                  .Sum(item => item.Quantity * item.UnitCost);

        GrossProfit = TotalRevenue - TotalCost - TotalTaxCollected; // Real profit excludes tax

        if (TotalRevenue > 0)
        {
            var margin = (GrossProfit / (TotalRevenue - TotalTaxCollected)) * 100;
            ProfitMargin = $"{margin:F2}%";
        }
        else
        {
            ProfitMargin = "0%";
        }

        // Cashier Performance
        CashierMetrics.Clear();
        var groupedByUser = filteredOrders.GroupBy(o => o.UserId);
        foreach (var group in groupedByUser)
        {
            var user = allUsers.FirstOrDefault(u => u.Id == group.Key);
            var username = user?.Username ?? "Unknown";

            CashierMetrics.Add(new CashierPerformance
            {
                Username = username,
                TotalOrders = group.Count(),
                TotalSales = group.Sum(o => o.TotalAmount)
            });
        }
    }
}

public class CashierPerformance
{
    public string Username { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalSales { get; set; }
}
