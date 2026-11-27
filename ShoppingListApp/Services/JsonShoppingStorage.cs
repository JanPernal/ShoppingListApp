using System.Text.Json;
using System.Text.Json.Serialization;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class JsonShoppingStorage : IShoppingStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };


    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "ShoppingList.json");
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<List<ShoppingList>> LoadAsync()
    {
        await _lock.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
                return [];

            await using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<ShoppingList>>(stream, JsonOptions) ?? [];
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(IEnumerable<ShoppingList> shoppingList)
    {
        await _lock.WaitAsync();
        try
        {
            var tempPath = _filePath + ".tmp";

            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, shoppingList, JsonOptions);
            }

            File.Move(tempPath, _filePath, overwrite: true);
        }
        finally
        {
            _lock.Release();
        }
    }
}