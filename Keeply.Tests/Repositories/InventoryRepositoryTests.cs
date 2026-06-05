using Moq;
using Xunit;
using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using Keeply.Data.Repositories;
using Keeply.Core.Interfaces.DataSources;

namespace Keeply.Tests.Repositories;

public class InventoryRepositoryTests
{
    private readonly Mock<ILocalInventoryDataSource> _localInventoryMock;
    private readonly Mock<ILocalProductDataSource> _localProductMock;
    private readonly Mock<IRemoteInventoryDataSource> _remoteInventoryMock;
    private readonly Mock<IRemoteProductDataSource> _remoteProductMock;
    private readonly Mock<INetworkService> _networkServiceMock;
    private readonly InventoryRepository _repository;

    private const string UserId = "test-user-id";

    public InventoryRepositoryTests()
    {
        _localInventoryMock = new Mock<ILocalInventoryDataSource>();
        _localProductMock = new Mock<ILocalProductDataSource>();
        _remoteInventoryMock = new Mock<IRemoteInventoryDataSource>();
        _remoteProductMock = new Mock<IRemoteProductDataSource>();
        _networkServiceMock = new Mock<INetworkService>();

        _repository = new InventoryRepository(
            _localInventoryMock.Object,
            _localProductMock.Object,
            _remoteInventoryMock.Object,
            _remoteProductMock.Object,
            _networkServiceMock.Object
        );
    }
    [Fact]
    public async Task GetUserInventoryAsync_WhenOffline_ReturnsOnlyLocalItemsOfCurrentUser()
    {
        // Arrange
        _networkServiceMock.Setup(n => n.IsConnected).Returns(false);

        var mixedItems = new List<InventoryItem>
        {
            new() { Id = "1", UserId = UserId },
            new() { Id = "2", UserId = "another-user" },
            new() { Id = "3", UserId = UserId }
        };
        _localInventoryMock.Setup(l => l.GetInventoryItemsAsync()).ReturnsAsync(mixedItems);

        // Act
        var result = await _repository.GetUserInventoryAsync(UserId);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal(UserId, item.UserId));
        _remoteInventoryMock.Verify(r => r.FetchInventoryItemsAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetUserInventoryAsync_WhenOnlineAndSynchronized_DoesNotTriggerSyncronise()
    {
        // Arrange
        _networkServiceMock.Setup(n => n.IsConnected).Returns(true);

        var localItems = new List<InventoryItem> { new() { Id = "item-1", UserId = UserId } };
        var remoteItems = new List<InventoryItem> { new() { Id = "item-1", UserId = UserId } };

        _localInventoryMock.Setup(l => l.GetInventoryItemsAsync()).ReturnsAsync(localItems);
        _remoteInventoryMock.Setup(r => r.FetchInventoryItemsAsync(UserId)).ReturnsAsync(remoteItems);

        // Act
        var result = await _repository.GetUserInventoryAsync(UserId);

        // Assert
        Assert.Single(result);
        // Проверяем, что повторного вызова FetchInventoryItemsAsync (из метода Syncronise) не произошло
        _remoteInventoryMock.Verify(r => r.FetchInventoryItemsAsync(UserId), Times.Exactly(1));
    }

    [Fact]
    public async Task GetUserInventoryAsync_WhenOnlineAndNotSynchronized_TriggersSyncroniseAndUploadsMissingItems()
    {
        // Arrange
        _networkServiceMock.Setup(n => n.IsConnected).Returns(true);

        var localItems = new List<InventoryItem> { new() { Id = "local-only", UserId = UserId } };
        var remoteItems = new List<InventoryItem>(); // На сервере пусто

        _localInventoryMock.Setup(l => l.GetInventoryItemsAsync()).ReturnsAsync(localItems);

        // Первый вызов в CheckIfSyncronised, второй — внутри Syncronise
        _remoteInventoryMock.SetupSequence(r => r.FetchInventoryItemsAsync(UserId))
            .ReturnsAsync(remoteItems)
            .ReturnsAsync(remoteItems);

        // Act
        var result = await _repository.GetUserInventoryAsync(UserId);

        // Assert
        _remoteInventoryMock.Verify(r => r.UploadInventoryItemAsync(It.Is<InventoryItem>(i => i.Id == "local-only")), Times.Once);
    }
    [Fact]
    public async Task AddOrUpdateItemAsync_WhenOffline_SavesOnlyLocally()
    {
        // Arrange
        _networkServiceMock.Setup(n => n.IsConnected).Returns(false);
        var product = new Product("Молоко", Keeply.Core.Enums.Measure.Pieces) { Id = "local-p-id" };
        var item = new InventoryItem { Id = "local-i-id", ProductId = product.Id, UserId = UserId };

        // Act
        await _repository.AddOrUpdateItemAsync(UserId, item, product);

        // Assert
        _localProductMock.Verify(l => l.SaveProductAsync(product), Times.Once);
        _localInventoryMock.Verify(l => l.SaveInventoryItemAsync(item), Times.Once);
        _remoteProductMock.Verify(r => r.UpsertProductAsync(It.IsAny<Product>()), Times.Never);
    }
    [Fact]
    public async Task RemoveItemAsync_WhenOnlineAndSynchronized_DeletesFromLocalAndRemote()
    {
        // Arrange
        _networkServiceMock.Setup(n => n.IsConnected).Returns(true);
        _localInventoryMock.Setup(l => l.GetInventoryItemsAsync()).ReturnsAsync(new List<InventoryItem>());
        _remoteInventoryMock.Setup(r => r.FetchInventoryItemsAsync(UserId)).ReturnsAsync(new List<InventoryItem>());
        await _repository.GetUserInventoryAsync(UserId); // Включаем флаг синхронизации

        const string itemIdToDelete = "target-item-id";

        // Act
        await _repository.RemoveItemAsync(UserId, itemIdToDelete);

        // Assert
        _localInventoryMock.Verify(l => l.DeleteInventoryItemAsync(itemIdToDelete), Times.Once);
        _remoteInventoryMock.Verify(r => r.DeleteInventoryItemAsync(itemIdToDelete), Times.Once);
    }
}