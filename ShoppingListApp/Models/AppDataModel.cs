namespace ShoppingListApp.Models;

public class AppDataModel
{
    public List<ProductModel> Products { get; } = new();
    public bool IsProductsLoaded { get; set; }
}
