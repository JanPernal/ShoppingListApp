using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class RecipeService
{
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;

    public RecipeService(StorageService storageService, AppDataModel data)
    {
        _storageService = storageService;
        _data = data;
    }

    public void Add(RecipeModel recipe)
    {
        _data.Recipes.Add(recipe);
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
        if (_data.IsRecipesLoaded)
        {
            return;
        }

        List<RecipeModel> loaded = await _storageService.LoadRecipesAsync();
        _data.Recipes.AddRange(loaded);
        if (_data.Recipes.Count == 0)
        {
            AddDefaultRecipes();
        }
        _data.IsRecipesLoaded = true;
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
            CategoryName = category
        };
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveRecipesAsync(_data.Recipes);
    }
}
