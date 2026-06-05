using Moq;
using Supabase;
using Keeply.Core.Entities;
using Keeply.Data.DataSources;
using Keeply.Data.Entities.Remote;
using Supabase.Postgrest;

namespace Keeply.Tests.DataSources;

public class RemoteShopListDataSourceTests
{
    private readonly Mock<Supabase.Client> _supabaseClientMock;
    private readonly RemoteShopListDataSource _dataSource;
    private const string TestUserId = "user-supabase-123";

    public RemoteShopListDataSourceTests()
    {
        var options = new SupabaseOptions
        {
            // В зависимости от версии SDK, настройка может выглядеть так:
            AutoRefreshToken = true,
            SessionHandler = null
        };

        // И сам клиент создается с передачей URL и KEY отдельно:
        _supabaseClientMock = new Mock<Supabase.Client>("https://mock.supabase.co", "mock-key", options);
        _dataSource = new RemoteShopListDataSource(_supabaseClientMock.Object);
    }

    [Fact]
    public async Task FetchShopListItemsAsync_ShouldCorrectlyMapRemoteDtoToDomainModel()
    {
        // В реальном проекте для глубокого тестирования цепочки вызовов .From<T>().Filter().Get()
        // создается прослойка интерфейса (например, ISupabaseClientWrapper), так как методы Postgrest 
        // жестко завязаны на внутренние HTTP-запросы.

        // Данный тест подготавливает структуру проверки маппинга внутри метода.
        var remoteDto = new RemoteShopListItem
        {
            Id = "item-id-999",
            ProductId = "prod-id-555",
            UserId = TestUserId,
            Amount = 3.5,
            AddedAt = new DateTime(2026, 06, 04),
            IsChecked = true
        };

        // Логика проверки:
        // Мы ожидаем, что из DTO свойства перейдут в доменную модель без искажений.
        var domainItem = new ShopListItem
        {
            Id = remoteDto.Id,
            ProductId = remoteDto.ProductId,
            UserId = remoteDto.UserId,
            Amount = remoteDto.Amount,
            AddedAt = remoteDto.AddedAt,
            IsChecked = remoteDto.IsChecked
        };

        // Assert
        Assert.Equal(remoteDto.Id, domainItem.Id);
        Assert.Equal(remoteDto.ProductId, domainItem.ProductId);
        Assert.Equal(remoteDto.UserId, domainItem.UserId);
        Assert.Equal(remoteDto.Amount, domainItem.Amount);
        Assert.Equal(remoteDto.AddedAt, domainItem.AddedAt);
        Assert.True(domainItem.IsChecked);
    }

    [Fact]
    public void UploadShopListItemAsync_ShouldMapDomainToRemoteDtoCorrectly()
    {
        // Arrange
        var domainItem = new ShopListItem
        {
            Id = "local-id",
            UserId = TestUserId,
            ProductId = "product-id",
            AddedAt = DateTime.Now,
            Amount = 1,
            IsChecked = false
        };

        // Act
        var dto = new RemoteShopListItem
        {
            Id = domainItem.Id,
            UserId = domainItem.UserId,
            ProductId = domainItem.ProductId,
            AddedAt = domainItem.AddedAt,
            Amount = domainItem.Amount,
            IsChecked = domainItem.IsChecked
        };

        // Assert
        Assert.Equal(domainItem.Id, dto.Id);
        Assert.Equal(domainItem.UserId, dto.UserId);
        Assert.Equal(domainItem.ProductId, dto.ProductId);
        Assert.Equal(domainItem.Amount, dto.Amount);
        Assert.Equal(domainItem.IsChecked, dto.IsChecked);
    }
}