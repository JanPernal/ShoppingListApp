using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class ProductsListViewModel : ObservableObject
{
    private readonly ProductService _products;

    public ObservableCollection<ProductViewModel> Products { get; } = new();

    public ProductsListViewModel(ProductService products)
    {
        _products = products;
    }

    public async Task LoadAsync()
    {
        await _products.LoadAsync();
        Products.Clear();
        foreach (ProductModel model in _products.Products.OrderBy(p => p.IsBought))
        {
            AddProduct(model);
        }
    }

    private void AddProduct(ProductModel model)
    {
        var product = new ProductViewModel(model);
        product.Changed += SaveProducts;
        product.BoughtChanged += MoveProduct;
        Products.Add(product);
    }

    private async void SaveProducts(ProductViewModel product)
    {
        await _products.SaveAsync();
    }

    private void MoveProduct(ProductViewModel product)
    {
        int oldIndex = Products.IndexOf(product);
        if (product.IsBought)
        {
            Products.Move(oldIndex, Products.Count - 1);
        }
        else
        {
            Products.Move(oldIndex, 0);
        }
    }

    [RelayCommand]
    private async Task Delete(ProductViewModel product)
    {
        _products.Remove(product.GetModel());
        Products.Remove(product);
        await _products.SaveAsync();
    }
}
