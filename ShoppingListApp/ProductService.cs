using System.Collections.ObjectModel;
using ShoppingListApp.Models;

namespace ShoppingListApp;

public class ProductService
{
    public ObservableCollection<ProductModel> Products { get; } = new();

    public void Add(ProductModel product)
    {
        if (CanAdd(product)) Products.Add(product);
    }

    public bool CanAdd(ProductModel product)
    {
        return !string.IsNullOrWhiteSpace(product.Name) &&
               !string.IsNullOrWhiteSpace(product.Unit) &&
               product.Quantity > 0;
    }
}