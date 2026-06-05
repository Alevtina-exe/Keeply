using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.Repositories;
public interface IInventoryRepository
{
    Task<List<InventoryItem>> GetUserInventoryAsync(string userId);
    Task AddOrUpdateItemAsync(string userId, InventoryItem item, Product product);
    Task AddOrUpdateListOfItemsAsync(string userId, List<InventoryItem> items);
    Task RemoveItemAsync(string userId, string id);
    Task InitializeOfflineDataAsync(string userId);
}