using System.Text.Json;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class StorageService
{
    private readonly string _productsPath = Path.Combine(FileSystem.AppDataDirectory, "products.json");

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
}
