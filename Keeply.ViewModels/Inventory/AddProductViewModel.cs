using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Core.Extensions;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;

namespace Keeply.ViewModels.Inventory;

public partial class AddProductViewModel : BaseViewModel
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly INavigationService _navigationService;
    private readonly string _userId;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _brand;

    [ObservableProperty]
    private double _initialQuantity = 1;

    [ObservableProperty]
    private double _currentQuantity = 1;

    [ObservableProperty]
    private DateTime _manufacturedAt = DateTime.Now.AddMonths(-1);

    [ObservableProperty]
    private DateTime _expiresAt = DateTime.Now.AddMonths(6);

    [ObservableProperty]
    private bool _dontSpecifyManufactured;

    [ObservableProperty]
    private bool _dontSpecifyExpires;

    [ObservableProperty]
    private string? _imageUrl = "default_item_icon.png";

    [ObservableProperty]
    private Measure _measure = Measure.Pieces;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))] // Автоматически дергает проверку CanExecute
    private bool _hasQuantityError;

    public List<string> MeasureOptions { get; }

    public string StringMeasure
    {
        get => Measure.GetDescription();
        set => Measure = EnumExtensions.GetEnumFromDescription<Measure>(value);
    }

    public AddProductViewModel(IInventoryRepository inventoryRepository,
        ILocalCacheService localCacheService,
        INavigationService navigationService)
    {
        _inventoryRepository = inventoryRepository;
        _navigationService = navigationService;
        _userId = localCacheService.GetCurrentUser()?.Id ?? "default_user";
        MeasureOptions = Enum.GetValues<Measure>().Cast<Measure>().Select(e => e.GetDescription()).ToList();
    }

    // Метод перенесен сюда для удобства работы с атрибутами
    partial void OnInitialQuantityChanged(double value) => ValidateQuantities();
    partial void OnCurrentQuantityChanged(double value) => ValidateQuantities();

    private void ValidateQuantities()
    {
        HasQuantityError = CurrentQuantity > InitialQuantity;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;

        var product = new Product(Name, Measure, Brand)
        {
            ImageUrl = ImageUrl == "default_item_icon.png" ? null : ImageUrl
        };

        var item = new InventoryItem
        {
            Id = Guid.NewGuid().ToString(),
            ProductId = product.Id,
            UserId = _userId,
            InitialQuantity = InitialQuantity,
            CurrentQuantity = CurrentQuantity,
            ManufacturedAt = DontSpecifyManufactured ? null : ManufacturedAt,
            ExpiresAt = DontSpecifyExpires ? null : ExpiresAt,
            Product = product
        };

        await _inventoryRepository.AddOrUpdateItemAsync(_userId, item, product);
        await _navigationService.GoToPageAsync("..");
    }

    private bool CanSave() => !HasQuantityError;

    [RelayCommand]
    private async Task SelectPhoto()
    {
        try
        {
            var photoPath = await _navigationService.GetPhotoPathAsync();
            if (photoPath != null) ImageUrl = photoPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка выбора фото: {ex.Message}");
        }
    }
}