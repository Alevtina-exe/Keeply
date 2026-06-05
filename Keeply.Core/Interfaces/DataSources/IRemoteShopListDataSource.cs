using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources
{
     public interface IRemoteShopListDataSource
     {
         Task<List<ShopListItem>> FetchShopListItemsAsync(string userId);
         Task UploadShopListItemAsync(ShopListItem item);
         Task DeleteShopListItemAsync(string id);
     }
}
