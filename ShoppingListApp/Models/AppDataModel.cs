namespace ShoppingListApp.Models;

public class AppDataModel
{
    public List<ProductModel> Products { get; } = new();
    public List<CategoryModel> Categories { get; } = new();
    public List<StoreModel> Stores { get; } = new();
    public List<RecipeModel> Recipes { get; } = new();
    public bool IsProductsLoaded { get; set; }
    public bool IsCategoriesLoaded { get; set; }
    public bool IsStoresLoaded { get; set; }
    public bool IsRecipesLoaded { get; set; }
}
