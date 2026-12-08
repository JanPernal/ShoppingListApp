using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class StoreService
{
    private readonly StorageService _storageService;
    private readonly AppDataModel _data;

    public StoreService(StorageService storageService, AppDataModel data)
    {
        _storageService = storageService;
        _data = data;
    }

    public void Add(StoreModel store)
    {
        _data.Stores.Add(store);
    }

    public List<string> GetNames()
    {
        return _data.Stores.Select(s => s.Name).ToList();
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
        return _data.Stores.Any(s => s.Name.ToLower() == name.ToLower());
    }

    public async Task LoadAsync()
    {
        if (_data.IsStoresLoaded)
        {
            return;
        }

        List<StoreModel> loaded = await _storageService.LoadStoresAsync();
        _data.Stores.AddRange(loaded);
        if (_data.Stores.Count == 0)
        {
            AddDefaultStores();
        }
        _data.IsStoresLoaded = true;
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
        await _storageService.SaveStoresAsync(_data.Stores);
    }

    public StoreModel GetOrCreate(string name)
    {
        StoreModel? store = _data.Stores.FirstOrDefault(s => s.Name.ToLower() == name.ToLower());
        if (store == null)
        {
            store = new StoreModel { Name = name };
            Add(store);
        }
        return store;
    }
}