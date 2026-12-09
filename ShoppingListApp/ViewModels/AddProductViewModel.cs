using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class AddProductViewModel : ObservableObject
{
    private readonly ProductService _products;
    private readonly CategoryService _categories;
    private readonly StoreService _stores;
    private readonly AppDataModel _data;

    public ObservableCollection<CategoryModel> Categories { get; } = new();
    public ObservableCollection<StoreModel> Stores { get; } = new();

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string quantityText = string.Empty;
    [ObservableProperty] private string unit = AppConstants.DefaultUnit;
    [ObservableProperty] private CategoryModel? category;
    [ObservableProperty] private StoreModel? store;
    [ObservableProperty] private bool isOptional;
    [ObservableProperty] private string statusMessage = string.Empty;

    public decimal Quantity => decimal.TryParse(QuantityText, out decimal quantity) ? quantity : 0;

    public AddProductViewModel(ProductService products, CategoryService categories, StoreService stores, AppDataModel data)
    {
        _products = products;
        _categories = categories;
        _stores = stores;
        _data = data;
    }

    [RelayCommand]
    private async Task Add()
    {
        var newProduct = new ProductModel()
        {
            Name = Name,
            Quantity = Quantity,
            IsBought = false,
            IsOptional = IsOptional,
            Unit = Unit,
            CategoryName = GetCategoryName(),
            StoreName = GetStoreName()
        };

        StatusMessage = _products.GetStatusMessage(newProduct);

        if (_products.CanAdd(newProduct))
        {
            _products.Add(newProduct);
            await _products.SaveAsync();
            Clear();
        }
    }

    private string GetCategoryName()
    {
        if (Category == null)
        {
            return string.Empty;
        }
        return Category.Name;
    }

    private string GetStoreName()
    {
        if (Store == null)
        {
            return AppConstants.AnyStore;
        }
        return Store.Name;
    }

    private void Clear()
    {
        Name = string.Empty;
        QuantityText = string.Empty;
        Unit = AppConstants.DefaultUnit;
        Store = _stores.GetOrCreate(AppConstants.AnyStore);
        IsOptional = false;
        StatusMessage = string.Empty;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        await _categories.LoadAsync();
        await _stores.LoadAsync();
        LoadCategories();
        LoadStores();
        Store = _stores.GetOrCreate(AppConstants.AnyStore);
    }

    private void LoadCategories()
    {
        Categories.Clear();
        foreach (CategoryModel category in _data.Categories)
        {
            Categories.Add(category);
        }
    }

    private void LoadStores()
    {
        Stores.Clear();
        foreach (StoreModel store in _data.Stores)
        {
            Stores.Add(store);
        }
    }
}
