using Avalonia.Controls;
using FluentAvalonia.UI.Controls;
using PosApp.Services;
using PosApp.ViewModels;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace PosApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnSelectionChanged(object? sender, FANavigationViewSelectionChangedEventArgs e)
    {
        var navService = App.Services?.GetRequiredService<INavigationService>();

        if (e.IsSettingsSelected)
        {
            navService?.NavigateTo<SettingsViewModel>();
            return;
        }

        if (e.SelectedItem is FANavigationViewItem nvi && nvi.Tag is string tag)
        {
            if (tag == "DashboardViewModel")
                navService?.NavigateTo<DashboardViewModel>();
            else if (tag == "PosViewModel")
                navService?.NavigateTo<PosViewModel>();
            else if (tag == "InventoryViewModel")
                navService?.NavigateTo<InventoryViewModel>();
            else if (tag == "ReportsViewModel")
                navService?.NavigateTo<ReportsViewModel>();
            else if (tag == "OrderHistoryViewModel")
                navService?.NavigateTo<OrderHistoryViewModel>();
            else if (tag == "ReturnsViewModel")
                navService?.NavigateTo<ReturnsViewModel>();
            else if (tag == "ShiftViewModel")
                navService?.NavigateTo<ShiftViewModel>();
            else if (tag == "CustomersViewModel")
                navService?.NavigateTo<CustomersViewModel>();
            else if (tag == "StaffViewModel")
                navService?.NavigateTo<StaffViewModel>();
        }
    }
}