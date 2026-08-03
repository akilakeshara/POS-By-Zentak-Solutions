using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;

namespace PosApp.ViewModels;

public partial class ReturnsViewModel : ViewModelBase
{
    private readonly IOrderService? _orderService;

    [ObservableProperty]
    public partial string SearchOrderId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial Order? CurrentOrder { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<ReturnItemModel> ReturnItems { get; set; } = new();

    public ReturnsViewModel(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public ReturnsViewModel() { }

    [RelayCommand]
    private async Task SearchOrderAsync()
    {
        if (_orderService == null || string.IsNullOrWhiteSpace(SearchOrderId)) return;

        if (int.TryParse(SearchOrderId, out int orderId))
        {
            var orders = await _orderService.GetAllOrdersAsync();
            CurrentOrder = orders.FirstOrDefault(o => o.Id == orderId);
            
            ReturnItems.Clear();
            if (CurrentOrder != null)
            {
                foreach (var item in CurrentOrder.OrderItems)
                {
                    ReturnItems.Add(new ReturnItemModel
                    {
                        OrderItem = item,
                        ReturnQuantity = 0,
                        IsSelected = false
                    });
                }
            }
        }
    }

    [RelayCommand]
    private async Task ProcessReturnAsync()
    {
        // Simple logic for returning items. We clear UI afterwards.
        CurrentOrder = null;
        ReturnItems.Clear();
        SearchOrderId = string.Empty;
    }
}

public partial class ReturnItemModel : ObservableObject
{
    public OrderItem OrderItem { get; set; } = null!;
    
    [ObservableProperty]
    public partial bool IsSelected { get; set; }
    
    [ObservableProperty]
    public partial decimal ReturnQuantity { get; set; }
}
