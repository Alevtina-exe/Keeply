using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using Keeply.Core.Messages;
using Keeply.ViewModels.Models;
using System.Collections.ObjectModel;

namespace Keeply.ViewModels.Inventory;

public partial class ShopListViewModel : BaseViewModel
{
    private readonly IShopListRepository _shoplistRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly ILocalCacheService _localCacheService;
    private readonly IMessageService _messageService;
    private readonly IDialogService _dialogService;
    private readonly string _userId;

    [ObservableProperty]
    private ShopListItemVm? _selectedItem;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _selectedFilterIndex = 0;

    [ObservableProperty]
    private bool _isAscending = true;

    [ObservableProperty]
    private string _sortIcon = "arrow_up_icon.png";

    public ObservableCollection<ShopListItemVm> Items { get; } = new();
    public ObservableCollection<ShopListItemVm> FilteredItems { get; } = new();

    public ShopListViewModel(
        IShopListRepository shoplistRepository,
        IInventoryRepository inventoryRepository,
        ILocalCacheService localCacheService,
        IDialogService dialogService,
        IMessageService messageService)
    {
        _shoplistRepository = shoplistRepository;
        _inventoryRepository = inventoryRepository;
        _localCacheService = localCacheService;
        _dialogService = dialogService;
        _messageService = messageService;
        _userId = localCacheService.GetCurrentUser()?.Id ?? "default_user";

        _messageService.Subscribe<ShopListUpdatedMessage>(this, async (_) => await ExecuteLoadItems());
    }

    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();
    partial void OnSelectedFilterIndexChanged(int value) => ApplyFilterAndSort();
    partial void OnIsAscendingChanged(bool value) => ApplyFilterAndSort();

    [RelayCommand]
    private void ToggleSortOrder()
    {
        IsAscending = !IsAscending;
        SortIcon = IsAscending ? "arrow_up_icon.png" : "arrow_down_icon.png";
    }

    [RelayCommand]
    private void SelectionChanged(ShopListItemVm? item)
    {
        if (item != null) item.IsChecked = !item.IsChecked;
    }

    [RelayCommand]
    private async Task AddSelected()
    {
        var selectedItems = Items.Where(i => i.IsChecked).ToList();
        if (selectedItems.Count == 0) return;

        var vm = new EntryInventoryItemsViewModel(_localCacheService, selectedItems);
        await _dialogService.ShowEntryInventoryItemsPopupAsync(vm);

        if (vm.Items.Count == 0) return;

        var extInventoryItems = vm.Items.Select(i => new InventoryItem
        {
            ProductId = i.ProductId,
            Product = i.Product,
            UserId = i.UserId,
            ManufacturedAt = i.ManufacturedAt,
            ExpiresAt = i.ExpiresAt,
            CurrentQuantity = i.InitialQuantity,
            InitialQuantity = i.InitialQuantity,
        }).ToList();

        await _inventoryRepository.AddOrUpdateListOfItemsAsync(_userId, extInventoryItems);
        _messageService.Send(new InventoryUpdatedMessage());

        ExecuteDeleteItems();
    }

    [RelayCommand]
    private async Task DeleteSelectedItems() => ExecuteDeleteItems();

    private async void ExecuteDeleteItems()
    {
        var selectedItems = Items.Where(i => i.IsChecked).ToList();
        if (selectedItems.Count == 0) return;

        var selectedItemsId = selectedItems.Select(i => i.Id).ToList();
        await _shoplistRepository.RemoveListOfItems(_userId, selectedItemsId);

        foreach (var i in selectedItems) Items.Remove(i);
        ApplyFilterAndSort();
    }

    [RelayCommand]
    public async Task ExecuteLoadItems()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            Items.Clear();
            var items = await _shoplistRepository.GetUserShopListAsync(_userId);
            foreach (var item in items)
            {
                Items.Add(new ShopListItemVm(_shoplistRepository, item));
            }
            ApplyFilterAndSort();
        }
        finally
        {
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
            1 => IsAscending ? result.OrderBy(i => i.Product?.Name) : result.OrderByDescending(i => i.Product?.Name),
            2 => IsAscending ? result.OrderBy(i => i.AddedAt) : result.OrderByDescending(i => i.AddedAt),
            _ => result
        };

        FilteredItems.Clear();
        foreach (var item in result) FilteredItems.Add(item);
    }

    ~ShopListViewModel() => _messageService.Unsubscribe<ShopListUpdatedMessage>(this);
}