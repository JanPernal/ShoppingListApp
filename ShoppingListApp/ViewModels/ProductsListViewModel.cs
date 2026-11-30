using System.Collections.ObjectModel;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public class ProductsListViewModel
{
    private readonly ProductService  _products;
    public ObservableCollection<ProductModel> Products  => _products.Products;
    public ProductsListViewModel(ProductService products)
    {
        _products = products;
    }
}