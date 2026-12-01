using ShoppingListApp.Pages;

namespace ShoppingListApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(NewRecipePage), typeof(NewRecipePage));
    }
}
