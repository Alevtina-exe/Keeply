using Keeply.Data.Entities.Local;
using SQLite;

namespace Keeply.Data.DataSources
{
    public class LocalShopListDataSource : ILocalShopListDataSource
    {
        private SQLiteAsyncConnection? _database;
        private readonly IFileService _fileService;

        public LocalShopListDataSource(IFileService fileService)
        {
            _fileService = fileService;
        }

        private async Task EnsureInitializedAsync()
        {
            if (_database != null) return;

            var dbPath = _fileService.GetDatabasePath("Keeply.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<LocalProduct>();
            await _database.CreateTableAsync<LocalShopListItem>();
        }

        public async Task InitAsync()
        {
            await EnsureInitializedAsync();
        }


        public async Task<List<ShopListItem>> GetShopListItemsAsync()
        {
            await EnsureInitializedAsync();

            var localItems = await _database!.Table<LocalShopListItem>()
                                      .Where(item => !item.IsDeletedLocal)
                                      .ToListAsync();

            if (!localItems.Any()) return new List<ShopListItem>();

            var localProducts = await _database!.Table<LocalProduct>().ToListAsync();

            var productsDict = localProducts.ToDictionary(p => p.Id);

            return localItems.Select(li => {
                productsDict.TryGetValue(li.ProductId, out var lp);

                return new ShopListItem
                {
                    Id = li.Id,
                    ProductId = li.ProductId,
                    UserId = li.UserId,
                    AddedAt = li.AddedAt,
                    Amount = li.Amount,
                    IsChecked = li.IsChecked,

                    Product = lp != null ? new Product
                    {
                        Id = lp.Id,
                        Name = lp.Name,
                        Brand = lp.Brand,
                        ImageUrl = lp.ImageUrl,
                        Measure = lp.Measure,
                    } : new Product { Name = "Неизвестный продукт" }
                };
            }).ToList();
        }
        public async Task<List<ShopListItem>> GetUnsyncedShopListItemsAsync()
        {
            await EnsureInitializedAsync();

            var localItems = await _database!.Table<LocalShopListItem>()
                                              .Where(item => !item.IsSynced)
                                              .ToListAsync();

            if (!localItems.Any()) return new List<ShopListItem>();

            var localProducts = await _database!.Table<LocalProduct>().ToListAsync();
            var productsDict = localProducts.ToDictionary(p => p.Id);

            return localItems.Select(li => {
                productsDict.TryGetValue(li.ProductId, out var lp);

                return new ShopListItem
                {
                    Id = li.Id,
                    ProductId = li.ProductId,
                    UserId = li.UserId,
                    AddedAt = li.AddedAt,
                    Amount = li.Amount,
                    IsChecked = li.IsChecked,

                    Product = lp != null ? new Product
                    {
                        Id = lp.Id,
                        Name = lp.Name,
                        Brand = lp.Brand,
                        ImageUrl = lp.ImageUrl,
                        Measure = lp.Measure,
                    } : new Product { Name = "Неизвестный продукт" }
                };
            }).ToList();
        }
        public async Task SaveShopListItemAsync(ShopListItem item)
        {
            await EnsureInitializedAsync();

            var existing = await _database!.Table<LocalShopListItem>()
                                            .Where(i => i.Id == item.Id)
                                            .FirstOrDefaultAsync();

            var localItem = new LocalShopListItem
            {
                Id = item.Id,
                ProductId = item.ProductId,
                UserId = item.UserId,
                AddedAt = item.AddedAt,
                Amount = item.Amount,
                IsChecked = item.IsChecked,

                IsSynced = existing?.IsSynced ?? false,
                IsDeletedLocal = existing?.IsDeletedLocal ?? false
            };

            await _database.InsertOrReplaceAsync(localItem);
        }

        public async Task DeleteShopListItemAsync(string id)
        {
            await EnsureInitializedAsync();

            var item = await _database!.Table<LocalShopListItem>().Where(i => i.Id == id).FirstOrDefaultAsync();
            if (item != null)
            {
                if (!item.IsSynced)
                {
                    await _database.DeleteAsync(item);
                }
                else
                {
                    item.IsDeletedLocal = true;
                    await _database.UpdateAsync(item);
                }
            }
        }

        public async Task ClearTableAsync()
        {
            if (_database == null) return;
            await _database.DeleteAllAsync<LocalShopListItem>();
        }
    }
}
