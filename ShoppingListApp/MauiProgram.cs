using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using ShoppingListApp.Models;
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
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-ExtraBold.ttf", "InterExtraBold");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        builder.Services.AddSingleton<AppDataModel>();

        builder.Services.AddSingleton<StorageService>();
        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddSingleton<CategoryService>();
        builder.Services.AddSingleton<StoreService>();
        builder.Services.AddSingleton<RecipeService>();
        builder.Services.AddSingleton<NavigationService>();

        builder.Services.AddTransient<AddProductPage>();
        builder.Services.AddTransient<ProductsListPage>();
        builder.Services.AddTransient<ProductsListViewModel>();
        builder.Services.AddTransient<AddProductViewModel>();
        builder.Services.AddTransient<CategoriesPage>();
        builder.Services.AddTransient<CategoriesViewModel>();
        builder.Services.AddTransient<StoresViewModel>();
        builder.Services.AddTransient<StoresPage>();
        builder.Services.AddTransient<ShopPage>();
        builder.Services.AddTransient<ShopViewModel>();
        builder.Services.AddTransient<RecipesPage>();
        builder.Services.AddTransient<RecipesViewModel>();
        builder.Services.AddTransient<NewRecipePage>();
        builder.Services.AddTransient<NewRecipeViewModel>();
        builder.Services.AddTransient<ExportImportPage>();
        builder.Services.AddTransient<ExportImportViewModel>();
        return builder.Build();
    }
}