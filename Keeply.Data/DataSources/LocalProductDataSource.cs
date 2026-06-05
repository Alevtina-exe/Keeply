using Keeply.Data.Entities.Local;
using SQLite;

namespace Keeply.Data.DataSources
{
    public class LocalProductDataSource : ILocalProductDataSource
    {
        private SQLiteAsyncConnection? _database;
        private readonly IFileService _fileService;

        public LocalProductDataSource(IFileService fileService)
        {
            _fileService = fileService;
        }


        private async Task EnsureInitializedAsync()
        {
            if (_database != null) return;

            var dbPath = _fileService.GetDatabasePath("Keeply.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<LocalProduct>();
        }


        public async Task InitAsync()
        {
            await EnsureInitializedAsync();
        }


        public async Task<List<Product>> GetProductsAsync()
        {
            await EnsureInitializedAsync();
            var localProducts = await _database!.Table<LocalProduct>().ToListAsync();

            return localProducts.Select(lp => new Product
            {
                Id = lp.Id,
                Name = lp.Name,
                Brand = lp.Brand,
                ImageUrl = lp.ImageUrl,
                Measure = lp.Measure,
            }).ToList();
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            await EnsureInitializedAsync();
            var lp = await _database!.Table<LocalProduct>().Where(p => p.Id == id).FirstOrDefaultAsync();

            if (lp == null) return null;

            return new Product
            {
                Id = lp.Id,
                Name = lp.Name,
                Brand = lp.Brand,
                ImageUrl = lp.ImageUrl,
                Measure = lp.Measure,
            };
        }

        public async Task<string> SaveProductAsync(Product product)
        {
            await EnsureInitializedAsync();

            var localProduct = new LocalProduct
            {
                Id = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                ImageUrl = product.ImageUrl,
                Measure = product.Measure,
            };

            await _database!.InsertOrReplaceAsync(localProduct);
            return product.Id;
        }

        public async Task DeleteProductByIdAsync(string id)
        {
            await EnsureInitializedAsync();

            var productToDelete = new LocalProduct { Id = id };
            await _database!.DeleteAsync(productToDelete);
        }

        public async Task ClearTableAsync()
        {
            if (_database == null) return;
            await _database.DeleteAllAsync<LocalProduct>();
        }
    }
}
