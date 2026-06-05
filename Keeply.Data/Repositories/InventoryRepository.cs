namespace Keeply.Data.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly ILocalInventoryDataSource _localDataSource;
    private readonly ILocalProductDataSource _localProductDataSource;
    private readonly IRemoteInventoryDataSource _remoteDataSource;
    private readonly IRemoteProductDataSource _remoteProductDataSource;
    private readonly INetworkService _networkService;
    private bool _isSyncronised = false;

    public InventoryRepository(
        ILocalInventoryDataSource localDataSource,
        ILocalProductDataSource localProductDataSource,
        IRemoteInventoryDataSource remoteDataSource,
        IRemoteProductDataSource remoteProductDataSource,
        INetworkService networkService)
    {
        _localDataSource = localDataSource;
        _localProductDataSource = localProductDataSource;
        _remoteDataSource = remoteDataSource;
        _remoteProductDataSource = remoteProductDataSource;
        _networkService = networkService;
    }

    private async Task<List<InventoryItem>> CheckIfSyncronised(string userId)
    {
        var localItems = (await _localDataSource
                .GetInventoryItemsAsync())
                .Where(i => i.UserId == userId).ToList();
        if (_networkService.IsConnected)
        {
            var localItemsSet = localItems
                .Select(i => i.Id)
                .ToHashSet();
            var remoteItemsSet = (await _remoteDataSource
                .FetchInventoryItemsAsync(userId))
                .Select(i => i.Id)
                .ToHashSet();
            _isSyncronised = localItemsSet.SetEquals(remoteItemsSet);
        }
        else
        {
            _isSyncronised = false;            
        }
        return localItems; 
    }

    private async Task Syncronise(string userId, List<InventoryItem> localItems)
    {
        var localItemsDict = localItems.ToDictionary(u => u.Id, u => u);
        var remoteItems = await _remoteDataSource.FetchInventoryItemsAsync(userId);
        foreach (var remoteItem in remoteItems)
        {
            if (!localItemsDict.TryGetValue(remoteItem.Id, out InventoryItem? item))
            {
                if (localItems.Count == 0)
                {
                    await _remoteDataSource.DeleteInventoryItemAsync(remoteItem.Id);
                }
            }
            else
            {
                if (remoteItem.ProductId != item.ProductId ||
                    remoteItem.InitialQuantity != item.InitialQuantity ||
                    remoteItem.CurrentQuantity != item.CurrentQuantity ||
                    remoteItem.ExpiresAt != item.ExpiresAt ||
                    remoteItem.ManufacturedAt != item.ManufacturedAt)
                {
                    await _remoteDataSource.UploadInventoryItemAsync(item);
                }
            }
        }
        var remoteItemsSet = remoteItems.Select(r => r.Id).ToHashSet();
        foreach (var localItem in localItems)
        {
            if (!remoteItemsSet.Contains(localItem.Id))
            {
                await _remoteDataSource.UploadInventoryItemAsync(localItem);
            }
        }
        _isSyncronised = true;
    }

    public async Task<List<InventoryItem>> GetUserInventoryAsync(string userId)
    {
        List<InventoryItem> inventoryItems = await CheckIfSyncronised(userId);
        if (_networkService.IsConnected)
        {
            if (!_isSyncronised)
            {
                try
                {
                    await Syncronise(userId, inventoryItems);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось обновить кэш из Supabase: {ex.Message}");
                    _isSyncronised = false;
                }
            }
        }
        else _isSyncronised = false;
        return inventoryItems;
    }

    public async Task AddOrUpdateItemAsync(string userId, InventoryItem item, Product product)
    {
        await _localProductDataSource.SaveProductAsync(product);
        await _localDataSource.SaveInventoryItemAsync(item);
        if (_networkService.IsConnected)
        {
            if (_isSyncronised)
            {
                try
                {
                    var newProductId = await _remoteProductDataSource.UpsertProductAsync(product);
                    await _localProductDataSource.DeleteProductByIdAsync(product.Id);
                    item.ProductId = newProductId;
                    product.Id = newProductId;
                    await _localProductDataSource.SaveProductAsync(product);
                    await _remoteDataSource.UploadInventoryItemAsync(item);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось добавить элемент в Supabase: {ex.Message}");
                    _isSyncronised = false;
                }
            }
            else
            {
                try
                {
                    var localItems = (await _localDataSource
                        .GetInventoryItemsAsync())
                        .Where(i => i.UserId == userId).ToList();
                    await Syncronise(userId, localItems);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось добавить элемент в Supabase: {ex.Message}");
                    _isSyncronised = false;
                }
            }
        }
        else _isSyncronised = false;
    }

    public async Task AddOrUpdateListOfItemsAsync(string userId, List<InventoryItem> items)
    {
        foreach (InventoryItem item in items)
        {
            await _localDataSource.SaveInventoryItemAsync(item);
        }

        if (_networkService.IsConnected)
        {
            if (_isSyncronised)
            {
                try
                {
                    foreach (InventoryItem item in items)
                    {
                        await _remoteDataSource.UploadInventoryItemAsync(item);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка отправки в Supabase (данные остались оффлайн): {ex.Message}");
                    _isSyncronised =false;
                }
            }
            else
            {
                try
                {
                    var localItems = (await _localDataSource
                        .GetInventoryItemsAsync())
                        .Where(i => i.UserId == userId).ToList();
                    await Syncronise(userId, localItems);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось добавить элемент в Supabase: {ex.Message}");
                    _isSyncronised = false;
                }
            }
        }
        else _isSyncronised = false;
    }

    public async Task RemoveItemAsync(string userId, string id)
    {
        await _localDataSource.DeleteInventoryItemAsync(id);

        if (_networkService.IsConnected)
        {
            if (_isSyncronised)
            {
                try
                {
                    await _remoteDataSource.DeleteInventoryItemAsync(id);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось удалить из Supabase прямо сейчас: {ex.Message}");
                }
            }
            else
            {
                try
                {
                    var localItems = (await _localDataSource
                        .GetInventoryItemsAsync())
                        .Where(i => i.UserId == userId).ToList();
                    await Syncronise(userId, localItems);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Не удалось добавить элемент в Supabase: {ex.Message}");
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
            await _localProductDataSource.ClearTableAsync();

            var remoteItems = (await _remoteDataSource.FetchInventoryItemsAsync(userId)).Where(i => i.UserId == userId);

            foreach (var item in remoteItems)
            {
                var product = await _remoteProductDataSource.GetProductByIdAsync(item.ProductId);
                if (product != null)
                {
                    await _localProductDataSource.SaveProductAsync(product);
                }
                else
                {
                    _isSyncronised = false;
                }
                await _localDataSource.SaveInventoryItemAsync(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при фоновой синхронизации: {ex.Message}");
            _isSyncronised = false;
        }
    }
}