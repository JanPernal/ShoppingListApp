using Microsoft.Extensions.DependencyInjection;

namespace ShoppingListApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // The colors are made for a light background, like in CounterApp
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}