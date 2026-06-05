using Keeply.Data.Entities.Remote;
using Supabase;

namespace Keeply.Data.DataSources
{
    public class RemoteShopListDataSource : IRemoteShopListDataSource
    {
        private readonly Client _supabaseClient;

        public RemoteShopListDataSource(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }


        public async Task<List<ShopListItem>> FetchShopListItemsAsync(string userId)
        {
            try
            {
                var response = await _supabaseClient.From<RemoteShopListItem>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, userId)
                    .Get();

                return response.Models.Select(dto => new ShopListItem
                {
                    Id = dto.Id,
                    ProductId = dto.ProductId,
                    UserId = dto.UserId,
                    Amount = dto.Amount,
                    AddedAt = dto.AddedAt,
                    IsChecked = dto.IsChecked,
                }).ToList();
            }
            catch (Exception ex)
            {

            }
            return new List<ShopListItem>();
        }
        public async Task UploadShopListItemAsync(ShopListItem item)
        {
            var dto = new RemoteShopListItem
            {
                Id = item.Id,
                UserId = item.UserId,
                ProductId = item.ProductId,
                AddedAt = item.AddedAt,
                Amount = item.Amount,
                IsChecked = item.IsChecked,
            };

            await _supabaseClient.From<RemoteShopListItem>().Upsert(dto);
        }
        public async Task DeleteShopListItemAsync(string id)
        {
            await _supabaseClient.From<RemoteShopListItem>()
                .Where(x => x.Id == id)
                .Delete();
        }
    }
}
