using CommunityToolkit.Mvvm.ComponentModel;
using PosApp.Models;
using PosApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class OrderHistoryViewModel : ViewModelBase
{
    private readonly IOrderService? _orderService;

    [ObservableProperty]
    public partial string Title { get; set; } = "Order History";

    [ObservableProperty]
    public partial ObservableCollection<Order> Orders { get; set; } = new();

    [ObservableProperty]
    public partial Order? SelectedOrder { get; set; }

    [ObservableProperty]
    public partial string StoreName { get; set; } = "ZENTAK POS";

    [ObservableProperty]
    public partial string ReceiptFooter { get; set; } = "Thank you for shopping!";

    public OrderHistoryViewModel(IOrderService orderService, ISettingsService settingsService)
    {
        _orderService = orderService;
        _ = InitializeAsync(settingsService);
    }

    private async Task InitializeAsync(ISettingsService settingsService)
    {
        var config = await settingsService.LoadSettingsAsync();
        StoreName = config.StoreName;
        ReceiptFooter = config.ReceiptFooter;

        await LoadOrdersAsync();
    }

    public OrderHistoryViewModel() { }

    private async Task LoadOrdersAsync()
    {
        if (_orderService == null) return;
        var orders = await _orderService.GetAllOrdersAsync();
        Orders = new ObservableCollection<Order>(orders);
    }

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private async Task PrintReceiptAsync(Avalonia.Controls.Control receiptControl)
    {
        if (SelectedOrder == null || receiptControl == null) return;

        var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(receiptControl);
        if (topLevel == null) return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Save Receipt As",
            DefaultExtension = "png",
            SuggestedFileName = $"Receipt_Order_{SelectedOrder.Id}.png",
            FileTypeChoices = new[] { Avalonia.Platform.Storage.FilePickerFileTypes.ImagePng }
        });

        if (file != null)
        {
            var bitmap = new Avalonia.Media.Imaging.RenderTargetBitmap(new Avalonia.PixelSize((int)receiptControl.Bounds.Width, (int)receiptControl.Bounds.Height), new Avalonia.Vector(96, 96));
            bitmap.Render(receiptControl);
            using var stream = await file.OpenWriteAsync();
            bitmap.Save(stream);
        }
    }
}
