using System.Collections.ObjectModel;
using ShoppingListApp.Models;

namespace ShoppingListApp;

public class ProductService
{
    public ObservableCollection<ProductModel> Products { get; } = new();

    public void Add(ProductModel product)
    {
       Products.Add(product);
    }

    public bool CanAdd(ProductModel product)
    {
        return !string.IsNullOrWhiteSpace(product.Name) &&
               !string.IsNullOrWhiteSpace(product.Unit) &&
               product.Quantity > 0;
    }

    public string GetStatusMessage(ProductModel product)
    {
        string statusMsg = "";
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            statusMsg += "Musisz ustawić nazwę produktu.\n";
        }
        if (product.Quantity <= 0)
        {
            statusMsg += "Ilość musi być większa niż 0";
        }

        return statusMsg;
    }
}