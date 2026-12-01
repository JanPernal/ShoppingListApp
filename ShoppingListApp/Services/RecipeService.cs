using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class RecipeService
{
    public List<RecipeModel> Recipes { get; } = new();
    private readonly StorageService _storageService;
    private bool _isLoaded;

    public RecipeService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public void Add(RecipeModel recipe)
    {
        Recipes.Add(recipe);
    }

    public bool CanAdd(RecipeModel recipe)
    {
        return string.IsNullOrEmpty(GetStatusMessage(recipe));
    }

    public string GetStatusMessage(RecipeModel recipe)
    {
        string statusMsg = "";
        if (string.IsNullOrWhiteSpace(recipe.Name))
        {
            statusMsg += "Musisz podać nazwę przepisu.\n";
        }
        if (recipe.Ingredients.Count == 0)
        {
            statusMsg += "Przepis musi mieć przynajmniej jeden składnik.";
        }

        return statusMsg;
    }

    public async Task LoadAsync()
    {
        if (_isLoaded)
        {
            return;
        }

        List<RecipeModel> loaded = await _storageService.LoadRecipesAsync();
        Recipes.AddRange(loaded);
        if (Recipes.Count == 0)
        {
            AddDefaultRecipes();
        }
        _isLoaded = true;
    }

    private void AddDefaultRecipes()
    {
        RecipeModel pancakes = new RecipeModel
        {
            Name = "Naleśniki",
            Description = "Zmiksuj wszystkie składniki, odstaw na 15 minut i smaż na rozgrzanej patelni."
        };
        pancakes.Ingredients.Add(CreateIngredient("Mąka", 0.5m, "kg", "Inne"));
        pancakes.Ingredients.Add(CreateIngredient("Mleko", 0.5m, "l", "Nabiał"));
        pancakes.Ingredients.Add(CreateIngredient("Jajka", 2, "szt", "Nabiał"));
        Add(pancakes);

        RecipeModel spaghetti = new RecipeModel
        {
            Name = "Spaghetti bolognese",
            Description = "Podsmaż cebulę i mięso, dodaj pomidory, duś 20 minut. Podawaj z ugotowanym makaronem."
        };
        spaghetti.Ingredients.Add(CreateIngredient("Makaron spaghetti", 0.5m, "kg", "Inne"));
        spaghetti.Ingredients.Add(CreateIngredient("Mięso mielone", 0.5m, "kg", "Mięso"));
        spaghetti.Ingredients.Add(CreateIngredient("Pomidory w puszce", 1, "szt", "Warzywa"));
        spaghetti.Ingredients.Add(CreateIngredient("Cebula", 1, "szt", "Warzywa"));
        Add(spaghetti);
    }

    private ProductModel CreateIngredient(string name, decimal quantity, string unit, string category)
    {
        return new ProductModel
        {
            Name = name,
            Quantity = quantity,
            Unit = unit,
            Category = category
        };
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveRecipesAsync(Recipes);
    }
}
