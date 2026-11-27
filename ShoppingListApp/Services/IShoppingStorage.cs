using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public interface IShoppingStorage
{
    Task<List<ShoppingList>> LoadAsync();
    Task SaveAsync(IEnumerable<ShoppingList> shoppingList);
}