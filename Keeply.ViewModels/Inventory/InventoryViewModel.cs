using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Extensions;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using Keeply.Core.Messages;
using System.Collections.ObjectModel;

namespace Keeply.ViewModels.Inventory;

public partial class InventoryViewModel : BaseViewModel
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IShopListRepository _shoplistRepository;
    private readonly IDialogService _dialogService;
    private readonly IMessageService _messageService;
    private readonly INavigationService _navigationService;
    private readonly string _userId;

    [ObservableProperty]
    private InventoryItem? _selectedItem;

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _selectedFilterIndex = 1;

    [ObservableProperty]
    private bool _isAscending = true;

    [ObservableProperty]
    private string _sortIcon = "arrow_up_icon.png";

    public ObservableCollection<InventoryItem> Items { get; } = new();
    public ObservableCollection<InventoryItem> FilteredItems { get; } = new();

    public InventoryViewModel(
        IInventoryRepository inventoryRepository,
        IShopListRepository shopListRepository,
        IMessageService messageService,
        ILocalCacheService localCacheService,
        IDialogService dialogService,
        INavigationService navigationService)
    {
        _inventoryRepository = inventoryRepository;
        _shoplistRepository = shopListRepository;
        _dialogService = dialogService;
        _messageService = messageService;
        _navigationService = navigationService;
        _userId = localCacheService.GetCurrentUser()?.Id ?? "default_user";

        _messageService.Subscribe<InventoryUpdatedMessage>(this, async (_) => await ExecuteLoadItems());
    }

    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();
    partial void OnSelectedFilterIndexChanged(int value) => ApplyFilterAndSort();
    partial void OnIsAscendingChanged(bool value) => ApplyFilterAndSort();

    [RelayCommand]
    private async Task GoToAddPage() => await _navigationService.GoToPageAsync("AddProductPage");

    [RelayCommand]
    private void Search() => ApplyFilterAndSort();

    [RelayCommand]
    private void ToggleSortOrder()
    {
        IsAscending = !IsAscending;
        SortIcon = IsAscending ? "arrow_up_icon.png" : "arrow_down_icon.png";
    }

    [RelayCommand]
    private async Task SelectionChanged(InventoryItem? item)
    {
        if (item == null) return;

        var navParams = new Dictionary<string, object> { { "Item", item } };

        await _navigationService.GoToPageAsync("EditProductPage", navParams);

        await Task.Delay(200);
        SelectedItem = null;
    }

    [RelayCommand]
    private async Task AddItemToShoplist(InventoryItem item)
    {
        if (item?.Product == null) return;

        if (await _shoplistRepository.IsProductInShoplist(item.Product.Id))
        {
            await _dialogService.ShowToastAsync("Продукт уже находится в списке покупок!");
            return;
        }

        var amount = await _dialogService.ShowEntryPopupAsync(item.Product.Measure.GetDescription());
        await _shoplistRepository.AddOrUpdateItemAsync(_userId, new ShopListItem
        {
            UserId = _userId,
            ProductId = item.Product.Id,
            Amount = amount,
            Product = item.Product,
        });
        _messageService.Send(new ShopListUpdatedMessage());
    }

    [RelayCommand]
    private async Task DeleteItem(InventoryItem item)
    {
        try
        {
            await _inventoryRepository.RemoveItemAsync(_userId, item.Id);
            Items.Remove(item);
            ApplyFilterAndSort();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при удалении: {ex.Message}");
        }
    }

    [RelayCommand]
    public async Task ExecuteLoadItems()
    {
        if (IsBusy) return;
        IsBusy = true;
        IsRefreshing = true;

        try
        {
            Items.Clear();
            var items = await _inventoryRepository.GetUserInventoryAsync(_userId);

            foreach (var item in items)
            {
                if (item.Product != null && string.IsNullOrEmpty(item.Product.ImageUrl))
                    item.Product.ImageUrl = "default_item_icon.png";

                Items.Add(item);
            }
            ApplyFilterAndSort();
        }
        finally
        {
            IsRefreshing = false;
            IsBusy = false;
        }
    }

    private void ApplyFilterAndSort()
    {
        var result = Items.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            result = result.Where(i => i.Product != null &&
                (i.Product.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (i.Product.Brand != null && i.Product.Brand.Contains(SearchText, StringComparison.OrdinalIgnoreCase))));
        }

        result = SelectedFilterIndex switch
        {
            0 => IsAscending ? result.OrderBy(i => i.Product?.Name) : result.OrderByDescending(i => i.Product?.Name),
            1 => IsAscending ? result.OrderBy(i => i.ExpiresAt ?? DateTime.MaxValue) : result.OrderByDescending(i => i.ExpiresAt ?? DateTime.MinValue),
            2 => IsAscending ? result.OrderBy(i => i.LeftPercent) : result.OrderByDescending(i => i.LeftPercent),
            _ => result
        };

        FilteredItems.Clear();
        foreach (var item in result) FilteredItems.Add(item);
    }

    ~InventoryViewModel() => _messageService.Unsubscribe<InventoryUpdatedMessage>(this);
}