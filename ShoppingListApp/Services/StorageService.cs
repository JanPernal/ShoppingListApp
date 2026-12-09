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

    private async Task SaveAsync<T>(string path, List<T> items)
    {
        try
        {
            string json = JsonSerializer.Serialize(items);
            await File.WriteAllTextAsync(path, json);
        }
        catch (IOException)
        {
            // The file is busy or the disk is full. We skip this save, the next change will save again.
        }
    }

    private async Task<List<T>> LoadAsync<T>(string path)
    {
        if (!File.Exists(path))
        {
            return new List<T>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
        catch (JsonException)
        {
            return new List<T>();
        }
        catch (IOException)
        {
            return new List<T>();
        }
    }

    public async Task SaveProductsAsync(List<ProductModel> products)
    {
        await SaveAsync(_productsPath, products);
    }

    public async Task<List<ProductModel>> LoadProductsAsync()
    {
        return await LoadAsync<ProductModel>(_productsPath);
    }

    public async Task SaveCategoriesAsync(List<CategoryModel> categories)
    {
        await SaveAsync(_categoriesPath, categories);
    }

    public async Task<List<CategoryModel>> LoadCategoriesAsync()
    {
        return await LoadAsync<CategoryModel>(_categoriesPath);
    }

    public async Task SaveStoresAsync(List<StoreModel> stores)
    {
        await SaveAsync(_storesPath, stores);
    }

    public async Task<List<StoreModel>> LoadStoresAsync()
    {
        return await LoadAsync<StoreModel>(_storesPath);
    }

    public async Task SaveRecipesAsync(List<RecipeModel> recipes)
    {
        await SaveAsync(_recipesPath, recipes);
    }

    public async Task<List<RecipeModel>> LoadRecipesAsync()
    {
        return await LoadAsync<RecipeModel>(_recipesPath);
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
        return await LoadAsync<ProductModel>(file.FullPath);
    }
}
