using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.Repositories
{
     public interface IShopListRepository
     {
        Task<List<ShopListItem>> GetUserShopListAsync(string userId);
        Task AddOrUpdateItemAsync(string userId, ShopListItem item);
        Task AddOrUpdateListOfItems(string userId, List<ShopListItem> items);
        Task RemoveItemAsync(string userId, string id);
        Task RemoveListOfItems(string userId, List<string> items);
        Task InitializeOfflineDataAsync(string userId);
        Task UpdateItemCheckStatus(string id, bool? status = null);
        Task<bool> IsProductInShoplist(string productId);
     }
}
