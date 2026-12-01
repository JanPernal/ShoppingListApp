using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Pages;

public partial class StoresPage : ContentPage
{
    private readonly StoresViewModel _viewModel;

    public StoresPage(StoresViewModel viewModel)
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