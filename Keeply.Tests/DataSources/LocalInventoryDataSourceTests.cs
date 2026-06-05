using Moq;
using Xunit;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Data.DataSources;
using Keeply.Data.Entities.Local;
using Keeply.Core.Interfaces.Services;

namespace Keeply.Tests.DataSources;

public class LocalInventoryDataSourceTests
{
    private readonly Mock<IFileService> _fileServiceMock;
    private readonly LocalInventoryDataSource _dataSource;

    public LocalInventoryDataSourceTests()
    {
        _fileServiceMock = new Mock<IFileService>();
        // Конфигурируем SQLite для работы в оперативной памяти
        _fileServiceMock.Setup(f => f.GetDatabasePath(It.IsAny<string>())).Returns(":memory:");

        _dataSource = new LocalInventoryDataSource(_fileServiceMock.Object);
    }

    [Fact]
    public async Task SaveInventoryItemAsync_ShouldInsertAndRetrieveCorrectlyWithProduct()
    {
        // Arrange
        await _dataSource.InitAsync();

        // Нам нужен LocalProductDataSource, чтобы наполнить таблицы сопутствующими данными
        var productDataSource = new LocalProductDataSource(_fileServiceMock.Object);
        var product = new Product("Кефир", Measure.Pieces, "Простоквашино") { Id = "prod-100" };
        await productDataSource.SaveProductAsync(product);

        var expectedItem = new InventoryItem
        {
            Id = "item-200",
            ProductId = "prod-100",
            UserId = "user-777",
            InitialQuantity = 2,
            CurrentQuantity = 1,
            ManufacturedAt = new DateTime(2026, 06, 01),
            ExpiresAt = new DateTime(2026, 06, 15)
        };

        // Act
        await _dataSource.SaveInventoryItemAsync(expectedItem);
        var items = await _dataSource.GetInventoryItemsAsync();

        // Assert
        var actualItem = Assert.Single(items);
        Assert.Equal(expectedItem.Id, actualItem.Id);
        Assert.Equal(expectedItem.UserId, actualItem.UserId);
        Assert.Equal("Кефир", actualItem.Product?.Name);
        Assert.Equal("Простоквашино", actualItem.Product?.Brand);
    }

    [Fact]
    public async Task DeleteInventoryItemAsync_WhenNotSynced_ShouldHardDeleteFromDatabase()
    {
        // Arrange
        await _dataSource.InitAsync();
        var item = new InventoryItem { Id = "unsynced-item", ProductId = "p", UserId = "u" };
        await _dataSource.SaveInventoryItemAsync(item);

        // Act
        await _dataSource.DeleteInventoryItemAsync("unsynced-item");
        var items = await _dataSource.GetInventoryItemsAsync();

        // Assert
        Assert.Empty(items);
    }

    [Fact]
    public async Task ClearTableAsync_ShouldRemoveAllRecordsFromInventoryTable()
    {
        // Arrange
        await _dataSource.InitAsync();
        await _dataSource.SaveInventoryItemAsync(new InventoryItem { Id = "1", ProductId = "p", UserId = "u" });
        await _dataSource.SaveInventoryItemAsync(new InventoryItem { Id = "2", ProductId = "p", UserId = "u" });

        // Act
        await _dataSource.ClearTableAsync();
        var items = await _dataSource.GetInventoryItemsAsync();

        // Assert
        Assert.Empty(items);
    }
}