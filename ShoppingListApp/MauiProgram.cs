using Microsoft.Extensions.Logging;
using ShoppingListApp.Pages;
using ShoppingListApp.Services;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        builder.Services.AddSingleton<StorageService>();
        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddSingleton<CategoryService>();
        builder.Services.AddSingleton<StoreService>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ProductsListPage>();
        builder.Services.AddTransient<ProductsListViewModel>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<CategoriesPage>();
        builder.Services.AddTransient<CategoriesViewModel>();
        builder.Services.AddTransient<StoresViewModel>();
        builder.Services.AddTransient<StoresPage>();
        builder.Services.AddTransient<ShopPage>();
        builder.Services.AddTransient<ShopViewModel>();
        return builder.Build();
    }
}