using ShoppingListApp.Pages;

namespace ShoppingListApp.Services;

public class NavigationService
{
    public async Task GoToNewRecipeAsync()
    {
        await Shell.Current.GoToAsync(nameof(NewRecipePage));
    }

    public async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
