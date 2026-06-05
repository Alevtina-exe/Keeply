using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources
{
    public interface ILocalShopListDataSource
    {
        Task InitAsync();
        Task<List<ShopListItem>> GetShopListItemsAsync();
        Task<List<ShopListItem>> GetUnsyncedShopListItemsAsync();
        Task SaveShopListItemAsync(ShopListItem item);
        Task DeleteShopListItemAsync(string id);
        Task ClearTableAsync();
    }
}
