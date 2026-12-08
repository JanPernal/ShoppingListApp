using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class RecipesViewModel : ObservableObject
{
    private readonly RecipeService _recipes;
    private readonly ProductService _products;
    private readonly NavigationService _navigation;
    private readonly AppDataModel _data;

    public ObservableCollection<RecipeModel> Recipes { get; } = new();

    [ObservableProperty] private string statusMessage = string.Empty;

    public RecipesViewModel(RecipeService recipes, ProductService products, NavigationService navigation, AppDataModel data)
    {
        _recipes = recipes;
        _products = products;
        _navigation = navigation;
        _data = data;
    }

    public async Task LoadAsync()
    {
        await _recipes.LoadAsync();
        await _products.LoadAsync();
        StatusMessage = string.Empty;
        LoadRecipes();
    }

    private void LoadRecipes()
    {
        Recipes.Clear();
        foreach (RecipeModel recipe in _data.Recipes)
        {
            Recipes.Add(recipe);
        }
    }

    [RelayCommand]
    private async Task AddToList(RecipeModel recipe)
    {
        foreach (ProductModel ingredient in recipe.Ingredients)
        {
            _products.Add(CopyIngredient(ingredient));
        }
        await _products.SaveAsync();
        StatusMessage = "Dodano składniki z przepisu: " + recipe.Name;
    }

    private ProductModel CopyIngredient(ProductModel ingredient)
    {
        return new ProductModel
        {
            Name = ingredient.Name,
            Quantity = ingredient.Quantity,
            Unit = ingredient.Unit,
            CategoryName = ingredient.CategoryName,
            IsBought = false
        };
    }

    [RelayCommand]
    private async Task OpenNewRecipe()
    {
        await _navigation.GoToNewRecipeAsync();
    }
}
