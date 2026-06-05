using Moq;
using Xunit;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Data.DataSources;
using Keeply.Core.Interfaces.Services;

namespace Keeply.Tests.DataSources;

public class LocalProductDataSourceTests
{
    private readonly Mock<IFileService> _fileServiceMock;
    private readonly LocalProductDataSource _dataSource;

    public LocalProductDataSourceTests()
    {
        _fileServiceMock = new Mock<IFileService>();
        _fileServiceMock.Setup(f => f.GetDatabasePath(It.IsAny<string>())).Returns(":memory:");

        _dataSource = new LocalProductDataSource(_fileServiceMock.Object);
    }

    [Fact]
    public async Task SaveProductAsync_ShouldSaveAndGetById()
    {
        // Arrange
        await _dataSource.InitAsync();
        var product = new Product("Творог", Measure.Grams, "Савушкин") { Id = "prod-abc" };

        // Act
        await _dataSource.SaveProductAsync(product);
        var retrieved = await _dataSource.GetProductByIdAsync("prod-abc");

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal("Творог", retrieved.Name);
        Assert.Equal("Савушкин", retrieved.Brand);
        Assert.Equal(Measure.Grams, retrieved.Measure);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenNotExists_ReturnsNull()
    {
        // Arrange
        await _dataSource.InitAsync();

        // Act
        var retrieved = await _dataSource.GetProductByIdAsync("non-existent-id");

        // Assert
        Assert.Null(retrieved);
    }

    [Fact]
    public async Task DeleteProductByIdAsync_ShouldRemoveProduct()
    {
        // Arrange
        await _dataSource.InitAsync();
        var product = new Product("Сок", Measure.Liters) { Id = "juice-id" };
        await _dataSource.SaveProductAsync(product);

        // Act
        await _dataSource.DeleteProductByIdAsync("juice-id");
        var retrieved = await _dataSource.GetProductByIdAsync("juice-id");

        // Assert
        Assert.Null(retrieved);
    }
}