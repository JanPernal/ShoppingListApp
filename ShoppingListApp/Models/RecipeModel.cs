namespace ShoppingListApp.Models;

public class RecipeModel
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<ProductModel> Ingredients { get; set; } = new();
}
