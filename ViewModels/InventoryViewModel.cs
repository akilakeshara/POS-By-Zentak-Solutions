using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace PosApp.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductService? _productService;

    [ObservableProperty]
    public partial string Title { get; set; } = "Inventory Management";

    [ObservableProperty]
    public partial ObservableCollection<Product> Products { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<Category> Categories { get; set; } = new();

    public ObservableCollection<string> UnitsOfMeasure { get; } = new() { "Pcs", "Kg", "L", "Pack" };

    [ObservableProperty]
    public partial Product? SelectedProduct { get; set; }

    [ObservableProperty]
    public partial Product CurrentProduct { get; set; } = new();

    public InventoryViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadDataAsync();
    }

    public InventoryViewModel() { }

    private async Task LoadDataAsync()
    {
        if (_productService == null) return;
        
        var products = await _productService.GetAllProductsAsync();
        Products = new ObservableCollection<Product>(products);

        var categories = await _productService.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Category>(categories);
    }

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value != null)
        {
            // Clone to avoid editing the grid directly before save
            CurrentProduct = new Product
            {
                Id = value.Id,
                Name = value.Name,
                Barcode = value.Barcode,
                Price = value.Price,
                WholesalePrice = value.WholesalePrice,
                CostPrice = value.CostPrice,
                StockQuantity = value.StockQuantity,
                UnitOfMeasure = value.UnitOfMeasure,
                IsTaxInclusive = value.IsTaxInclusive,
                CategoryId = value.CategoryId,
                ImagePath = value.ImagePath
            };
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedProduct = null;
        CurrentProduct = new Product();
    }

    [RelayCommand]
    private async Task SaveProductAsync()
    {
        if (_productService == null || string.IsNullOrWhiteSpace(CurrentProduct.Name)) return;

        if (CurrentProduct.Id == 0)
        {
            await _productService.AddProductAsync(CurrentProduct);
        }
        else
        {
            await _productService.UpdateProductAsync(CurrentProduct);
        }

        await LoadDataAsync();
        ClearForm();
    }

    [RelayCommand]
    private async Task SelectImageAsync(IStorageProvider storageProvider)
    {
        if (storageProvider == null) return;

        var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Product Image",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        if (files.Count > 0)
        {
            CurrentProduct.ImagePath = files[0].Path.LocalPath;
            OnPropertyChanged(nameof(CurrentProduct));
        }
    }

    [RelayCommand]
    private async Task DeleteProductAsync()
    {
        if (_productService == null || SelectedProduct == null) return;

        await _productService.DeleteProductAsync(SelectedProduct.Id);
        await LoadDataAsync();
        ClearForm();
    }
}
