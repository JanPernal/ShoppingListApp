using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class ProductService
{
    public List<ProductModel> Products { get; } = new();

    public void Add(ProductModel product)
    {
       Products.Add(product);
    }

    public void Remove(ProductModel product)
    {
        Products.Remove(product);
    }

    public bool CanAdd(ProductModel product)
    {
        return string.IsNullOrEmpty(GetStatusMessage(product));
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
