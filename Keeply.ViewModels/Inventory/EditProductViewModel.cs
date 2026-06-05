using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Core.Extensions;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;

namespace Keeply.ViewModels.Inventory;

public partial class EditProductViewModel(
    IInventoryRepository inventoryRepository,
    ILocalCacheService localCacheService,
    INavigationService navigationService,
    IDialogService dialogService) : BaseViewModel, INavigatedAware
{
    private readonly string _userId = localCacheService.GetCurrentUser()?.Id ?? "default_user";

    [ObservableProperty]
    private InventoryItem? _selectedItem;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _brand;

    [ObservableProperty]
    private double _initialQuantity;

    [ObservableProperty]
    private double _currentQuantity;

    [ObservableProperty]
    private DateTime _manufacturedAt = DateTime.Now;

    [ObservableProperty]
    private DateTime _expiresAt = DateTime.Now;

    [ObservableProperty]
    private bool _dontSpecifyManufactured;

    [ObservableProperty]
    private bool _dontSpecifyExpires;

    [ObservableProperty]
    private string? _imageUrl;

    [ObservableProperty]
    private Measure _measure = Measure.Pieces;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private bool _hasQuantityError;

    public List<string> MeasureOptions { get; } = Enum.GetValues<Measure>().Cast<Measure>().Select(e => e.GetDescription()).ToList();

    public string StringMeasure
    {
        get => Measure.GetDescription();
        set => Measure = EnumExtensions.GetEnumFromDescription<Measure>(value);
    }

    public DateTime Now => DateTime.Now;

    public void OnNavigatedTo(IDictionary<string, object> parameters)
    {
        if (parameters.TryGetValue("Item", out var itemObj) && itemObj is InventoryItem item)
        {
            SelectedItem = item;
        }
    }

    partial void OnSelectedItemChanged(InventoryItem? value)
    {
        if (value != null) LoadItemData(value);
    }

    partial void OnInitialQuantityChanged(double value) => ValidateQuantities();
    partial void OnCurrentQuantityChanged(double value) => ValidateQuantities();

    private void ValidateQuantities()
    {
        HasQuantityError = CurrentQuantity > InitialQuantity;
    }

    private void LoadItemData(InventoryItem item)
    {
        Name = item.Product?.Name ?? string.Empty;
        Brand = item.Product?.Brand;
        InitialQuantity = item.InitialQuantity;
        CurrentQuantity = item.CurrentQuantity;
        ImageUrl = item.Product?.ImageUrl ?? "default_item_icon.png";
        Measure = item.Product?.Measure ?? Measure.Pieces;

        DontSpecifyManufactured = !item.ManufacturedAt.HasValue;
        ManufacturedAt = item.ManufacturedAt ?? DateTime.Now;

        DontSpecifyExpires = !item.ExpiresAt.HasValue;
        ExpiresAt = item.ExpiresAt ?? DateTime.Now;

        OnPropertyChanged(nameof(StringMeasure));
    }

    [RelayCommand]
    private async Task SelectPhoto()
    {
        try
        {
            var photoPath = await navigationService.GetPhotoPathAsync();
            if (photoPath != null) ImageUrl = photoPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка выбора фото: {ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name) || SelectedItem == null) return;

        if (SelectedItem.Product != null)
        {
            SelectedItem.Product.Name = Name;
            SelectedItem.Product.Brand = Brand;
            SelectedItem.Product.ImageUrl = ImageUrl;
            SelectedItem.Product.Measure = Measure;
        }

        SelectedItem.InitialQuantity = InitialQuantity;
        SelectedItem.CurrentQuantity = CurrentQuantity;
        SelectedItem.ManufacturedAt = DontSpecifyManufactured ? null : ManufacturedAt;
        SelectedItem.ExpiresAt = DontSpecifyExpires ? null : ExpiresAt;

        await inventoryRepository.AddOrUpdateItemAsync(_userId, SelectedItem, SelectedItem.Product!);
        await navigationService.GoToPageAsync("..");
    }

    private bool CanSave() => !HasQuantityError;

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedItem == null) return;

        bool confirm = await dialogService.DisplayAlertAsync("Удаление", $"Вы уверены, что хотите удалить {Name}?", "Да", "Нет");
        if (confirm)
        {
            await inventoryRepository.RemoveItemAsync(_userId, SelectedItem.Id);
            await navigationService.GoToPageAsync("..");
        }
    }
}