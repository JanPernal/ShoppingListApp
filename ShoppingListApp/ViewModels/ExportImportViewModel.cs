using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class ExportImportViewModel : ObservableObject
{
    private readonly ProductService _products;
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;
    private readonly CategoryService _categories;
    private readonly StoreService _stores;

    [ObservableProperty] private string statusMessage = string.Empty;

    public ExportImportViewModel(ProductService products, StorageService storageService, AppDataModel data, CategoryService categories, StoreService stores)
    {
        _products = products;
        _storageService = storageService;
        _data = data;
        _categories = categories;
        _stores = stores;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private async Task Export()
    {
        bool isSaved = await _storageService.ExportProductsAsync(_data.Products);
        if (isSaved)
        {
            StatusMessage = "Lista została zapisana.";
        }
        else
        {
            StatusMessage = "Nie zapisano listy.";
        }
    }

    [RelayCommand]
    private async Task Import()
    {
        List<ProductModel> imported = await _storageService.ImportProductsAsync();
        foreach (ProductModel product in imported)
        {
            _products.Add(product);
        }
        await _products.SaveAsync();
        await _categories.SaveAsync();
        await _stores.SaveAsync();
        StatusMessage = "Zaimportowano produkty: " + imported.Count;
    }
}
