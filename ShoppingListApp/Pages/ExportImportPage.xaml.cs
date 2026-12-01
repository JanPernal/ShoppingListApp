using ShoppingListApp.ViewModels;

namespace ShoppingListApp.Pages;

public partial class ExportImportPage : ContentPage
{
    private readonly ExportImportViewModel _viewModel;

    public ExportImportPage(ExportImportViewModel viewModel)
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
