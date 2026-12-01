using System.Text;
using System.Text.Json;
using CommunityToolkit.Maui.Storage;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class StorageService
{
    private readonly string _productsPath = Path.Combine(FileSystem.AppDataDirectory, "products.json");
    private readonly string _categoriesPath = Path.Combine(FileSystem.AppDataDirectory, "categories.json");
    private readonly string _storesPath = Path.Combine(FileSystem.AppDataDirectory, "stores.json");
    private readonly string _recipesPath = Path.Combine(FileSystem.AppDataDirectory, "recipes.json");

    public async Task SaveProductsAsync(List<ProductModel> products)
    {
        string json = JsonSerializer.Serialize(products);
        await File.WriteAllTextAsync(_productsPath, json);
    }

    public async Task<List<ProductModel>> LoadProductsAsync()
    {
        if (!File.Exists(_productsPath))
        {
            return new List<ProductModel>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_productsPath);
            return JsonSerializer.Deserialize<List<ProductModel>>(json) ?? new List<ProductModel>();
        }
        catch (JsonException)
        {
            return new List<ProductModel>();
        }

    }

    public async Task SaveCategoriesAsync(List<CategoryModel> categories)
    {
        string json = JsonSerializer.Serialize(categories);
        await File.WriteAllTextAsync(_categoriesPath, json);
    }

    public async Task<List<CategoryModel>> LoadCategoriesAsync()
    {
        if (!File.Exists(_categoriesPath))
        {
            return new List<CategoryModel>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_categoriesPath);
            return JsonSerializer.Deserialize<List<CategoryModel>>(json) ?? new List<CategoryModel>();
        }
        catch (JsonException)
        {
            return new List<CategoryModel>();
        }
    }

    public async Task SaveStoresAsync(List<StoreModel> stores)
    {
        string json = JsonSerializer.Serialize(stores);
        await File.WriteAllTextAsync(_storesPath, json);
    }

    public async Task<List<StoreModel>> LoadStoresAsync()
    {
        if (!File.Exists(_storesPath))
        {
            return new List<StoreModel>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_storesPath);
            return JsonSerializer.Deserialize<List<StoreModel>>(json) ?? new List<StoreModel>();
        }
        catch (JsonException)
        {
            return new List<StoreModel>();
        }
    }

    public async Task SaveRecipesAsync(List<RecipeModel> recipes)
    {
        string json = JsonSerializer.Serialize(recipes);
        await File.WriteAllTextAsync(_recipesPath, json);
    }

    public async Task<List<RecipeModel>> LoadRecipesAsync()
    {
        if (!File.Exists(_recipesPath))
        {
            return new List<RecipeModel>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_recipesPath);
            return JsonSerializer.Deserialize<List<RecipeModel>>(json) ?? new List<RecipeModel>();
        }
        catch (JsonException)
        {
            return new List<RecipeModel>();
        }
    }

    public async Task<bool> ExportProductsAsync(List<ProductModel> products)
    {
        string json = JsonSerializer.Serialize(products);
        using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        FileSaverResult result = await FileSaver.Default.SaveAsync("lista-zakupow.json", stream);
        return result.IsSuccessful;
    }

    public async Task<List<ProductModel>> ImportProductsAsync()
    {
        FileResult? file = await FilePicker.Default.PickAsync();
        if (file == null)
        {
            return new List<ProductModel>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(file.FullPath);
            return JsonSerializer.Deserialize<List<ProductModel>>(json) ?? new List<ProductModel>();
        }
        catch (JsonException)
        {
            return new List<ProductModel>();
        }
    }
}
