using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class ShopViewModel : ObservableObject
{
    private readonly ProductService _products;
    private readonly StoreService _stores;
    private readonly AppDataModel _data;

    public ObservableCollection<ProductViewModel> Products { get; } = new();
    public ObservableCollection<string> Stores { get; } = new();
    public List<string> SortOptions { get; } = new() { "Kategoria", "Nazwa", "Ilość" };

    [ObservableProperty] private string selectedStore = "Wszystkie";
    [ObservableProperty] private string selectedSort = "Kategoria";

    public ShopViewModel(ProductService products, StoreService stores, AppDataModel data)
    {
        _products = products;
        _stores = stores;
        _data = data;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        await _stores.LoadAsync();
        LoadStores();
        SelectedStore = "Wszystkie";
        ShowProducts();
    }

    private void LoadStores()
    {
        Stores.Clear();
        Stores.Add("Wszystkie");
        foreach (string storeName in _stores.GetNames())
        {
            Stores.Add(storeName);
        }
    }

    partial void OnSelectedStoreChanged(string value)
    {
        ShowProducts();
    }

    partial void OnSelectedSortChanged(string value)
    {
        ShowProducts();
    }

    private void ShowProducts()
    {
        Products.Clear();
        foreach (ProductModel model in GetSortedProducts())
        {
            AddProduct(model);
        }
    }

    private List<ProductModel> GetSortedProducts()
    {
        List<ProductModel> visible = _data.Products.Where(p => IsVisible(p)).ToList();
        switch (SelectedSort)
        {
            case "Nazwa":
            {
                return visible.OrderBy(p => p.Name).ToList();
            }
            case "Ilość":
            {
                return visible.OrderBy(p => p.Quantity).ToList();
            }
            default:
            {
                return visible.OrderBy(p => p.CategoryName).ThenBy(p => p.Name).ToList();
            }
        }
    }

    private bool IsVisible(ProductModel product)
    {
        return !product.IsBought && MatchesStore(product);
    }

    private bool MatchesStore(ProductModel product)
    {
        return SelectedStore == "Wszystkie"
               || product.StoreName == SelectedStore
               || product.StoreName == "Dowolny";
    }

    private void AddProduct(ProductModel model)
    {
        var product = new ProductViewModel(model);
        product.Changed += SaveProducts;
        product.BoughtChanged += RemoveProduct;
        Products.Add(product);
    }

    private async void SaveProducts(ProductViewModel product)
    {
        await _products.SaveAsync();
    }

    private void RemoveProduct(ProductViewModel product)
    {
        Products.Remove(product);
    }
}
