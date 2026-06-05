using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources
{
    public interface ILocalProductDataSource
    {
        Task InitAsync();
        Task<List<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<string> SaveProductAsync(Product product);
        Task DeleteProductByIdAsync(string id);
        Task ClearTableAsync();
    }
}
