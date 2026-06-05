using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources;

public interface ILocalInventoryDataSource
{
    Task InitAsync();

    Task<List<InventoryItem>> GetInventoryItemsAsync();
    Task<List<InventoryItem>> GetUnsyncedItemsAsync();
    Task SaveInventoryItemAsync(InventoryItem item);
    Task DeleteInventoryItemAsync(string id);
    Task ClearTableAsync();
}