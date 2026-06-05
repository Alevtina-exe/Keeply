using Moq;
using Xunit;
using Keeply.Core.Entities;
using Keeply.Core.Enums;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using Keeply.ViewModels.Inventory;

namespace Keeply.Tests.ViewModels;

public class EditProductViewModelTests
{
    private readonly Mock<IInventoryRepository> _inventoryRepoMock;
    private readonly Mock<ILocalCacheService> _cacheServiceMock;
    private readonly User _testUser;

    public EditProductViewModelTests()
    {
        _inventoryRepoMock = new Mock<IInventoryRepository>();
        _cacheServiceMock = new Mock<ILocalCacheService>();

        _testUser = new User { Id = "user-123", Email = "test@keeply.ru" };
        _cacheServiceMock.Setup(c => c.GetCurrentUser()).Returns(_testUser);
    }

    [Fact]
    public void SelectedItem_Set_ShouldCorrectlyLoadDataIntoProperties()
    {
        // Arrange
        var vm = new EditProductViewModel(_inventoryRepoMock.Object, _cacheServiceMock.Object);

        var product = new Product("Томаты", Measure.Kilograms, "Помидорка")
        {
            ImageUrl = "tomatoes.png"
        };

        var item = new InventoryItem
        {
            Id = "item-id-1",
            ProductId = "prod-id-1",
            UserId = _testUser.Id,
            InitialQuantity = 5.0,
            CurrentQuantity = 2.5,
            ManufacturedAt = new DateTime(2026, 05, 01),
            ExpiresAt = new DateTime(2026, 08, 01),
            Product = product
        };

        // Act
        vm.SelectedItem = item;

        // Assert
        Assert.Equal("Томаты", vm.Name);
        Assert.Equal("Помидорка", vm.Brand);
        Assert.Equal(5.0, vm.InitialQuantity);
        Assert.Equal(2.5, vm.CurrentQuantity);
        Assert.Equal("tomatoes.png", vm.ImageUrl);
        Assert.False(vm.DontSpecifyManufactured);
        Assert.False(vm.DontSpecifyExpires);
        Assert.False(vm.HasQuantityError);
    }

    [Fact]
    public void SelectedItem_WithNullDates_ShouldSetDontSpecifyFlagsToTrue()
    {
        // Arrange
        var vm = new EditProductViewModel(_inventoryRepoMock.Object, _cacheServiceMock.Object);
        var item = new InventoryItem
        {
            InitialQuantity = 1,
            CurrentQuantity = 1,
            ManufacturedAt = null,
            ExpiresAt = null,
            Product = new Product("Вода", Measure.Liters)
        };

        // Act
        vm.SelectedItem = item;

        // Assert
        Assert.True(vm.DontSpecifyManufactured);
        Assert.True(vm.DontSpecifyExpires);
    }

    [Fact]
    public void InputInvalidQuantities_OnExistingItem_ShouldTriggerHasQuantityError()
    {
        // Arrange
        var vm = new EditProductViewModel(_inventoryRepoMock.Object, _cacheServiceMock.Object);
        var item = new InventoryItem
        {
            InitialQuantity = 2,
            CurrentQuantity = 2,
            Product = new Product("Сыр", Measure.Pieces)
        };
        vm.SelectedItem = item;

        // Act
        vm.CurrentQuantity = 5; // Нарушаем условие (Осталось 5 из 2)

        // Assert
        Assert.True(vm.HasQuantityError);
        Assert.False(vm.SaveCommand.CanExecute(null));
    }
}