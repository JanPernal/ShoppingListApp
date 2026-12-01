using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Pages;

public partial class NewRecipePage : ContentPage
{
    private readonly NewRecipeViewModel _viewModel;

    public NewRecipePage(NewRecipeViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
