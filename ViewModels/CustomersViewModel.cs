using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly ICustomerService? _customerService;

    [ObservableProperty]
    public partial string Title { get; set; } = "Customer Management";

    [ObservableProperty]
    public partial ObservableCollection<Customer> Customers { get; set; } = new();

    [ObservableProperty]
    public partial Customer? SelectedCustomer { get; set; }

    [ObservableProperty]
    public partial string NewCustomerName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewCustomerPhone { get; set; } = string.Empty;

    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
        _ = LoadCustomersAsync();
    }

    public CustomersViewModel() { }

    private async Task LoadCustomersAsync()
    {
        if (_customerService == null) return;
        var customers = await _customerService.GetAllCustomersAsync();
        Customers = new ObservableCollection<Customer>(customers);
    }

    [RelayCommand]
    private async Task SaveCustomerAsync()
    {
        if (_customerService == null || string.IsNullOrWhiteSpace(NewCustomerName) || string.IsNullOrWhiteSpace(NewCustomerPhone))
            return;

        var existing = await _customerService.GetCustomerByPhoneAsync(NewCustomerPhone);
        if (existing != null)
        {
            // Update existing? Or just prevent duplicate. Let's prevent duplicate for now.
            return;
        }

        var customer = new Customer
        {
            Name = NewCustomerName,
            PhoneNumber = NewCustomerPhone,
            LoyaltyPoints = 0
        };

        await _customerService.AddCustomerAsync(customer);
        await LoadCustomersAsync();
        ClearForm();
    }

    [RelayCommand]
    private async Task DeleteCustomerAsync()
    {
        if (_customerService == null || SelectedCustomer == null) return;

        await _customerService.DeleteCustomerAsync(SelectedCustomer.Id);
        await LoadCustomersAsync();
    }

    [RelayCommand]
    private void ClearForm()
    {
        NewCustomerName = string.Empty;
        NewCustomerPhone = string.Empty;
        SelectedCustomer = null;
    }
}
