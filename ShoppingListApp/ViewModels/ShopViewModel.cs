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
    private readonly StoreModel _allStores = new StoreModel { Name = AppConstants.AllStores };

    public ObservableCollection<ProductViewModel> Products { get; } = new();
    public ObservableCollection<StoreModel> Stores { get; } = new();

    [ObservableProperty] private StoreModel? selectedStore;
    [ObservableProperty] private int selectedSortIndex;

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
        SelectedStore = _allStores;
        ShowProducts();
    }

    private void LoadStores()
    {
        Stores.Clear();
        Stores.Add(_allStores);
        foreach (StoreModel store in _data.Stores)
        {
            Stores.Add(store);
        }
    }

    partial void OnSelectedStoreChanged(StoreModel? value)
    {
        ShowProducts();
    }

    partial void OnSelectedSortIndexChanged(int value)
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
        SortOption sort = (SortOption)SelectedSortIndex;
        switch (sort)
        {
            case SortOption.Name:
            {
                return visible.OrderBy(p => p.Name).ToList();
            }
            case SortOption.Quantity:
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
        return SelectedStore == null
               || SelectedStore == _allStores
               || product.Store == SelectedStore
               || product.StoreName == AppConstants.AnyStore;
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
