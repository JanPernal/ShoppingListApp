using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class StoreService
{
    public List<StoreModel> Stores { get; } = new();
    private readonly StorageService _storageService;
    private bool _isLoaded;

    public StoreService(StorageService storageService)
    {
        _storageService = storageService;
    }

    public void Add(StoreModel store)
    {
        Stores.Add(store);
    }

    public List<string> GetNames()
    {
        return Stores.Select(s => s.Name).ToList();
    }

    public bool CanAdd(StoreModel store)
    {
        return string.IsNullOrEmpty(GetStatusMessage(store));
    }

    public string GetStatusMessage(StoreModel store)
    {
        string statusMsg = "";
        if (string.IsNullOrWhiteSpace(store.Name))
        {
            statusMsg += "Musisz podać nazwę sklepu.";
        }
        if (Exists(store.Name))
        {
            statusMsg += "Taki sklep już istnieje.";
        }

        return statusMsg;
    }

    private bool Exists(string name)
    {
        return Stores.Any(s => s.Name.ToLower() == name.ToLower());
    }

    public async Task LoadAsync()
    {
        if (_isLoaded)
        {
            return;
        }

        List<StoreModel> loaded = await _storageService.LoadStoresAsync();
        Stores.AddRange(loaded);
        if (Stores.Count == 0)
        {
            AddDefaultStores();
        }
        _isLoaded = true;
    }

    private void AddDefaultStores()
    {
        string[] names = { "Dowolny", "Biedronka", "Lidl", "Żabka", "Auchan", "Aldi" };
        foreach (string name in names)
        {
            Add(new StoreModel { Name = name });
        }
    }

    public async Task SaveAsync()
    {
        await _storageService.SaveStoresAsync(Stores);
    }
}