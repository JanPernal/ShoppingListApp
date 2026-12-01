using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ProductService _products;
    private readonly CategoryService _categories;
    private readonly StoreService _stores;

    public ObservableCollection<string> Categories { get; } = new();
    public ObservableCollection<string> Stores { get; } = new();

    public MainViewModel(ProductService products, CategoryService categories, StoreService stores)
    {
        _products = products;
        _categories = categories;
        _stores = stores;
    }

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string quantityText = string.Empty;
    public decimal Quantity => decimal.TryParse(QuantityText, out decimal quantity) ? quantity : 0;
    [ObservableProperty] private string unit = "szt";
    [ObservableProperty] private string category = string.Empty;
    [ObservableProperty] private string store = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;

    [RelayCommand]
    private async Task Add()
    {
        var newProduct = new ProductModel()
        {
            Name = Name,
            Quantity = Quantity,
            IsBought = false,
            Unit = Unit,
            Category = Category,
            Store = Store
        };

        StatusMessage = _products.GetStatusMessage(newProduct);

        if (_products.CanAdd(newProduct))
        {
            _products.Add(newProduct);
            await _products.SaveAsync();
            Clear();
        }
    }

    private void Clear()
    {
        Name =  string.Empty;
        QuantityText = string.Empty;
        Unit = "szt";
        Store = "Dowolny";
        StatusMessage = string.Empty;

    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        await _categories.LoadAsync();
        await _stores.LoadAsync();
        LoadCategories();
        LoadStores();
    }

    private void LoadCategories()
    {
        Categories.Clear();
        foreach (string categoryName in _categories.GetNames())
        {
            Categories.Add(categoryName);
        }
    }

    private void LoadStores()
    {
        Stores.Clear();
        foreach (string storeName in _stores.GetNames())
        {
            Stores.Add(storeName);
        }
    }
}