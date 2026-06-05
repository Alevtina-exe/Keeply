using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources
{
    public interface IRemoteProductDataSource
    {
        Task<List<Product>> FetchProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<string> UpsertProductAsync(Product product);

    }
}
