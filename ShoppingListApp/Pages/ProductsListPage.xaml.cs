using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Pages;

public partial class ProductsListPage : ContentPage
{
    private readonly ProductsListViewModel _viewModel;

    public ProductsListPage(ProductsListViewModel viewModel)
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
