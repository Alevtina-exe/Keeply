using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources;

public interface IRemoteInventoryDataSource
{
    Task<List<InventoryItem>> FetchInventoryItemsAsync(string userId);
    Task UploadInventoryItemAsync(InventoryItem item);
    Task DeleteInventoryItemAsync(string id);
}