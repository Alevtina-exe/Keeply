using Supabase.Gotrue;
using System.Diagnostics;

namespace Keeply.Data.Repositories
{
    public class ShopListRepository : IShopListRepository
    {
        private readonly ILocalShopListDataSource _localDataSource;
        private readonly ILocalProductDataSource _localProductDataSource;
        private readonly IRemoteShopListDataSource _remoteDataSource;
        private readonly IRemoteProductDataSource _remoteProductDataSource;
        private readonly INetworkService _networkService;
        private bool _isSyncronised = false;

        public ShopListRepository(
            ILocalShopListDataSource localDataSource,
            ILocalProductDataSource localProductDataSource,
            IRemoteShopListDataSource remoteDataSource,
            IRemoteProductDataSource remoteProductDataSource,
            INetworkService networkService)
        {
            _localDataSource = localDataSource;
            _localProductDataSource = localProductDataSource;
            _remoteDataSource = remoteDataSource;
            _remoteProductDataSource = remoteProductDataSource;
            _networkService = networkService;
        }

        private async Task<List<ShopListItem>> CheckIfSyncronised(string userId)
        {
            var localItems = (await _localDataSource.GetShopListItemsAsync())
                .Where(i => i.UserId == userId).ToList();

            if (_networkService.IsConnected)
            {
                var localItemsSet = localItems.Select(i => i.Id).ToHashSet();
                var remoteItemsSet = (await _remoteDataSource.FetchShopListItemsAsync(userId))
                    .Select(i => i.Id).ToHashSet();

                _isSyncronised = localItemsSet.SetEquals(remoteItemsSet);
            }
            else
            {
                _isSyncronised = false;
            }
            return localItems;
        }

        private async Task Syncronise(string userId, List<ShopListItem> localItems)
        {
            var localItemsDict = localItems.ToDictionary(u => u.Id, u => u);
            var remoteItems = await _remoteDataSource.FetchShopListItemsAsync(userId);

            foreach (var remoteItem in remoteItems)
            {
                if (!localItemsDict.TryGetValue(remoteItem.Id, out ShopListItem? item))
                {
                    if (localItems.Count == 0)
                    {
                        await _remoteDataSource.DeleteShopListItemAsync(remoteItem.Id);
                    }
                }
                else
                {
                    if (remoteItem.ProductId != item.ProductId ||
                        remoteItem.Amount != item.Amount ||
                        remoteItem.AddedAt != item.AddedAt ||
                        remoteItem.IsChecked != item.IsChecked)
                    {
                        await _remoteDataSource.UploadShopListItemAsync(item);
                    }
                }
            }

            var remoteItemsSet = remoteItems.Select(r => r.Id).ToHashSet();
            foreach (var localItem in localItems)
            {
                if (!remoteItemsSet.Contains(localItem.Id))
                {
                    await _remoteDataSource.UploadShopListItemAsync(localItem);
                }
            }
            _isSyncronised = true;
        }

        public async Task<List<ShopListItem>> GetUserShopListAsync(string userId)
        {
            List<ShopListItem> shopListItems = await CheckIfSyncronised(userId);
            if (_networkService.IsConnected)
            {
                if (!_isSyncronised)
                {
                    try
                    {
                        await Syncronise(userId, shopListItems);
                        shopListItems = (await _localDataSource.GetShopListItemsAsync())
                            .Where(i => i.UserId == userId).ToList();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось обновить кэш из Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
            }
            else _isSyncronised = false;

            return shopListItems;
        }

        public async Task AddOrUpdateItemAsync(string userId, ShopListItem item)
        {
            await _localDataSource.SaveShopListItemAsync(item);

            if (_networkService.IsConnected)
            {
                if (_isSyncronised)
                {
                    try
                    {
                        await _remoteDataSource.UploadShopListItemAsync(item);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось добавить элемент списка в Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
                else
                {
                    try
                    {
                        var localItems = (await _localDataSource.GetShopListItemsAsync())
                            .Where(i => i.UserId == userId).ToList();
                        await Syncronise(userId, localItems);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось добавить элемент списка в Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
            }
            else _isSyncronised = false;
        }

        public async Task AddOrUpdateListOfItems(string userId, List<ShopListItem> items)
        {
            foreach (ShopListItem item in items)
            {
                await _localDataSource.SaveShopListItemAsync(item);
            }

            if (_networkService.IsConnected)
            {
                if (_isSyncronised)
                {
                    try
                    {
                        foreach (ShopListItem item in items)
                        {
                            await _remoteDataSource.UploadShopListItemAsync(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Ошибка отправки списка в Supabase (данные остались оффлайн): {ex.Message}");
                        _isSyncronised = false;
                    }
                }
                else
                {
                    try
                    {
                        var localItems = (await _localDataSource.GetShopListItemsAsync())
                            .Where(i => i.UserId == userId).ToList();
                        await Syncronise(userId, localItems);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось добавить элементы списка в Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
            }
            else _isSyncronised = false;
        }

        public async Task RemoveItemAsync(string userId, string id)
        {
            await _localDataSource.DeleteShopListItemAsync(id);

            if (_networkService.IsConnected)
            {
                if (_isSyncronised)
                {
                    try
                    {
                        await _remoteDataSource.DeleteShopListItemAsync(id);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось удалить элемент списка из Supabase прямо сейчас: {ex.Message}");
                    }
                }
                else
                {
                    try
                    {
                        var localItems = (await _localDataSource.GetShopListItemsAsync())
                            .Where(i => i.UserId == userId).ToList();
                        await Syncronise(userId, localItems);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось синхронизировать удаление в Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
            }
            else _isSyncronised = false;
        }

        public async Task RemoveListOfItems(string userId, List<string> items)
        {
            foreach (var id in items)
            {
                await _localDataSource.DeleteShopListItemAsync(id);
            }

            if (_networkService.IsConnected)
            {
                if (_isSyncronised)
                {
                    try
                    {
                        foreach (var id in items)
                        {
                            await _remoteDataSource.DeleteShopListItemAsync(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось удалить пачку элементов списка из Supabase: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
                else
                {
                    try
                    {
                        var localItems = (await _localDataSource.GetShopListItemsAsync())
                            .Where(i => i.UserId == userId).ToList();
                        await Syncronise(userId, localItems);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Не удалось запустить синхронизацию при удалении пачки: {ex.Message}");
                        _isSyncronised = false;
                    }
                }
            }
            else _isSyncronised = false;
        }

        public async Task InitializeOfflineDataAsync(string userId)
        {
            if (!_networkService.IsConnected) return;

            try
            {
                await _localDataSource.ClearTableAsync();

                var remoteItems = (await _remoteDataSource.FetchShopListItemsAsync(userId))
                    .Where(i => i.UserId == userId);

                foreach (var item in remoteItems)
                {
                    await _localDataSource.SaveShopListItemAsync(item);
                }
                _isSyncronised = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при фоновой инициализации списка покупок: {ex.Message}");
                _isSyncronised = false;
            }
        }

        public async Task UpdateItemCheckStatus(string id, bool? status = null)
        {
            var localItems = await _localDataSource.GetShopListItemsAsync();
            var item = localItems.FirstOrDefault(i => i.Id == id);

            if (item != null)
            {
                item.IsChecked = status ?? !item.IsChecked;
                await _localDataSource.SaveShopListItemAsync(item);

                if (_networkService.IsConnected)
                {
                    if (_isSyncronised)
                    {
                        try
                        {
                            await _remoteDataSource.UploadShopListItemAsync(item);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Не удалось обновить статус чека на сервере: {ex.Message}");
                            _isSyncronised = false;
                        }
                    }
                    else
                    {
                        try
                        {
                            var allUserItems = localItems.Where(i => i.UserId == item.UserId).ToList();
                            await Syncronise(item.UserId, allUserItems);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Не удалось синхронизировать статус чека: {ex.Message}");
                            _isSyncronised = false;
                        }
                    }
                }
                else _isSyncronised = false;
            }
        }

        public async Task<bool> IsProductInShoplist(string productId)
        {
            var localItems = await _localDataSource.GetShopListItemsAsync();
            return localItems.Any(i => i.ProductId == productId && !i.IsChecked);
        }
    }
}