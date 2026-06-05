using Keeply.Core.Enums;
using Keeply.Data.Entities.Remote;
using Supabase.Postgrest;
using System.IO;

namespace Keeply.Data.DataSources
{
    public class RemoteProductDataSource : IRemoteProductDataSource
    {
        private readonly Supabase.Client _supabaseClient;
        private const string BucketName = "product_pictures";

        public RemoteProductDataSource(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<List<Product>> FetchProductsAsync()
        {
            var response = await _supabaseClient.From<RemoteProduct>().Get();

            return response.Models.Select(dto => new Product
            {
                Id = dto.Id,
                Name = dto.Name,
                Brand = dto.Brand,
                ImageUrl = dto.ImageUrl,
                Measure = Enum.Parse<Measure>(dto.Measure, true),
            }).ToList();
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            var response = await _supabaseClient.From<RemoteProduct>()
                .Filter("id", Constants.Operator.Equals, id)
                .Single();

            if (response == null) return null;

            return new Product
            {
                Id = response.Id,
                Name = response.Name,
                Brand = response.Brand,
                ImageUrl = response.ImageUrl,
                Measure = Enum.Parse<Measure>(response.Measure, true),
            };
        }

        public async Task<string> UpsertProductAsync(Product product)
        {
            var existingResponse = await _supabaseClient.From<RemoteProduct>()
                .Filter("name", Constants.Operator.Equals, product.Name)
                .Filter("brand", Constants.Operator.Equals, product.Brand)
                .Filter("image_url", Constants.Operator.Equals, product.ImageUrl)
                .Filter("measure", Constants.Operator.Equals, product.Measure.ToString().ToLower())
                .Single();
            var exist = await _supabaseClient.From<RemoteProduct>()
                .Filter("id", Constants.Operator.Equals, product.Id).Single();

            if (exist != null)
            {
                return exist.Id;
            }

            string finalImageUrl = product.ImageUrl;

            if (!string.IsNullOrEmpty(product.ImageUrl) && IsLocalPath(product.ImageUrl))
            {
                var currentUser = _supabaseClient.Auth.CurrentUser;
                if (currentUser == null)
                {
                    throw new UnauthorizedAccessException("Пользователь не авторизован. Загрузка изображения продукта невозможна.");
                }

                string userId = currentUser.Id;
                string extension = Path.GetExtension(product.ImageUrl);
                string supabaseStoragePath = $"{userId}/{product.Id}{extension}";

                try
                {
                    await _supabaseClient.Storage
                        .From(BucketName)
                        .Upload(product.ImageUrl, supabaseStoragePath, new Supabase.Storage.FileOptions { Upsert = true });

                    finalImageUrl = _supabaseClient.Storage
                        .From(BucketName)
                        .GetPublicUrl(supabaseStoragePath);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Storage Error] Ошибка загрузки локального файла: {ex.Message}");
                }
            }
            var dto = new RemoteProduct
            {
                Id = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                ImageUrl = finalImageUrl,
                Measure = product.Measure.ToString().ToLower(),
            };

            var insertResponse = await _supabaseClient.From<RemoteProduct>().Insert(dto);

            return insertResponse.Model.Id;
        }
        private bool IsLocalPath(string path)
        {
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return File.Exists(path);
        }
    }
}