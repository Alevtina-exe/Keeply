using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Services;
using Keeply.ViewModels.Models;
using System.Collections.ObjectModel;

namespace Keeply.ViewModels.Inventory;

public partial class EntryInventoryItemsViewModel : BaseViewModel
{
    private readonly string _userId;

    [ObservableProperty]
    private ObservableCollection<EntryInventoryItemVm> _items = new();

    public event Action? OnRequestClose;
    public DateTime Now => DateTime.Now;

    public EntryInventoryItemsViewModel(ILocalCacheService localCacheService, List<ShopListItemVm> shoplistItems)
    {
        _userId = localCacheService.GetCurrentUser()?.Id ?? "default_user";

        foreach (var item in shoplistItems)
        {
            var originalItem = new InventoryItem
            {
                ProductId = item.Product?.Id ?? "",
                Product = item.Product,
                ManufacturedAt = null,
                ExpiresAt = null,
                UserId = _userId,
                InitialQuantity = item.Amount,
                CurrentQuantity = item.Amount,
            };

            Items.Add(new EntryInventoryItemVm(originalItem));
        }
    }

    [RelayCommand]
    private void ClosePopup()
    {
        OnRequestClose?.Invoke();
    }

    [RelayCommand]
    private void Cancel()
    {
        Items.Clear();
        OnRequestClose?.Invoke();
    }
}