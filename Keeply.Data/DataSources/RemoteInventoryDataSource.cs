using Keeply.Data.Entities.Remote;
using Supabase;

namespace Keeply.Data.DataSources;

public class RemoteInventoryDataSource : IRemoteInventoryDataSource
{
    private readonly Client _supabaseClient;

    public RemoteInventoryDataSource(Client supabaseClient)
    {
        _supabaseClient = supabaseClient;
    }


    public async Task<List<InventoryItem>> FetchInventoryItemsAsync(string userId)
    {
        try
        {
            var response = await _supabaseClient.From<RemoteInventoryItem>()
                .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, userId)
                .Get();

            return response.Models.Select(dto => new InventoryItem
            {
                Id = dto.Id,
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                ManufacturedAt = dto.ManufacturedAt,
                ExpiresAt = dto.ExpiresAt,
                InitialQuantity = dto.InitialQuantity,
                CurrentQuantity = dto.CurrentQuantity
            }).ToList();
        }
        catch (Exception ex)
        {

        }
        return new List<InventoryItem>();
    }

    public async Task UploadInventoryItemAsync(InventoryItem item)
    {
        var dto = new RemoteInventoryItem
        {
            Id = item.Id,
            UserId = item.UserId,
            ProductId = item.ProductId,
            ManufacturedAt = item.ManufacturedAt,
            ExpiresAt = item.ExpiresAt,
            InitialQuantity = item.InitialQuantity,
            CurrentQuantity = item.CurrentQuantity
        };

        await _supabaseClient.From<RemoteInventoryItem>().Upsert(dto);
    }

    public async Task DeleteInventoryItemAsync(string id)
    {
        await _supabaseClient.From<RemoteInventoryItem>()
            .Where(x => x.Id == id)
            .Delete();
    }

}