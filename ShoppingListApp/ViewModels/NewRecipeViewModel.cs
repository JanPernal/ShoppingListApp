using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp.ViewModels;

public partial class NewRecipeViewModel : ObservableObject
{
    private readonly RecipeService _recipes;
    private readonly ProductService _products;
    private readonly CategoryService _categories;
    private readonly NavigationService _navigation;
    private readonly AppDataModel _data;

    public ObservableCollection<ProductModel> Ingredients { get; } = new();
    public ObservableCollection<CategoryModel> Categories { get; } = new();

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string ingredientName = string.Empty;
    [ObservableProperty] private string ingredientQuantityText = string.Empty;
    [ObservableProperty] private string ingredientUnit = AppConstants.DefaultUnit;
    [ObservableProperty] private CategoryModel? ingredientCategory;
    [ObservableProperty] private string statusMessage = string.Empty;

    public NewRecipeViewModel(RecipeService recipes, ProductService products, CategoryService categories, NavigationService navigation, AppDataModel data)
    {
        _recipes = recipes;
        _products = products;
        _categories = categories;
        _navigation = navigation;
        _data = data;
    }

    public async Task LoadAsync()
    {
        await _recipes.LoadAsync();
        await _categories.LoadAsync();
        LoadCategories();
    }

    private void LoadCategories()
    {
        Categories.Clear();
        foreach (CategoryModel category in _data.Categories)
        {
            Categories.Add(category);
        }
    }

    [RelayCommand]
    private void AddIngredient()
    {
        var ingredient = new ProductModel()
        {
            Name = IngredientName,
            Quantity = GetIngredientQuantity(),
            Unit = IngredientUnit,
            CategoryName = GetIngredientCategoryName()
        };

        StatusMessage = _products.GetStatusMessage(ingredient);

        if (_products.CanAdd(ingredient))
        {
            Ingredients.Add(ingredient);
            ClearIngredient();
        }
    }

    private decimal GetIngredientQuantity()
    {
        decimal.TryParse(IngredientQuantityText, out decimal quantity);
        return quantity;
    }

    private string GetIngredientCategoryName()
    {
        if (IngredientCategory == null)
        {
            return string.Empty;
        }
        return IngredientCategory.Name;
    }

    private void ClearIngredient()
    {
        IngredientName = string.Empty;
        IngredientQuantityText = string.Empty;
        IngredientUnit = AppConstants.DefaultUnit;
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private async Task Save()
    {
        var newRecipe = new RecipeModel()
        {
            Name = Name,
            Description = Description,
            Ingredients = Ingredients.ToList()
        };

        StatusMessage = _recipes.GetStatusMessage(newRecipe);

        if (_recipes.CanAdd(newRecipe))
        {
            _recipes.Add(newRecipe);
            await _recipes.SaveAsync();
            await _navigation.GoBackAsync();
        }
    }
}
