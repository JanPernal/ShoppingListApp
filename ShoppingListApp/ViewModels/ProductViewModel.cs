using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingListApp.Models;

namespace ShoppingListApp.ViewModels;

public partial class ProductViewModel : ObservableObject
{
    public event Action? Changed;
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private UnitOfMeasure unit;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
    private decimal quantity;

    [ObservableProperty]
    private string quantityText = "0";

    private bool _isUpdatingFromText;

    [ObservableProperty]
    private bool isBought = false;

    [ObservableProperty]
    private bool isOptional = false;

    [ObservableProperty]
    private string store = "";
    public Guid CategoryId { get; set; }

    [RelayCommand]
    private void Increment()
    {
        Quantity++;
    }

    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Decrement()
    {
        Quantity--;
    }

    public Product ToModel()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            Unit = Unit,
            Quantity = Quantity,
            IsBought = IsBought,
            IsOptional = IsOptional,
            Store = Store,
            CategoryId = CategoryId
        };
    }

    public ProductViewModel FromModel(Product p)
    {
        return new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Unit = p.Unit,
            Quantity = p.Quantity,
            IsBought = p.IsBought,
            IsOptional = p.IsOptional,
            Store = p.Store,
            CategoryId = p.CategoryId
        };
    }

    private bool CanDecrement()
    {
        return Quantity > 0;
    }

    partial void OnQuantityChanged(decimal value)
    {
        if (!_isUpdatingFromText)
        {
            QuantityText = value.ToString("0.###", CultureInfo.CurrentCulture);
        }
        Changed?.Invoke(this, EventArgs.Empty);

    }

    partial void OnQuantityTextChanged(string value)
    {
        if (decimal.TryParse(value, Numberstyles.Number, CultureInfo.CurrentCulture, out var q) && q >= 0)
        {
            _isUpdatingFromText = true;
            Quantity = q;
            _isUpdatingFromText = false;
        }
    }
}