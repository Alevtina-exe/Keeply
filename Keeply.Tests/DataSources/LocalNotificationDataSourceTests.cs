using Moq;
using Xunit;
using Keeply.Core.Entities;
using Keeply.Data.DataSources;
using Keeply.Core.Interfaces.Services;

namespace Keeply.Tests.DataSources;

public class LocalNotificationDataSourceTests
{
    private readonly Mock<IFileService> _fileServiceMock;
    private readonly LocalNotificationDataSource _dataSource;
    private const string TargetUserId = "user-notification-test";

    public LocalNotificationDataSourceTests()
    {
        _fileServiceMock = new Mock<IFileService>();
        _fileServiceMock.Setup(f => f.GetDatabasePath(It.IsAny<string>())).Returns(":memory:");

        _dataSource = new LocalNotificationDataSource(_fileServiceMock.Object);
    }

    [Fact]
    public async Task SaveSettingAsync_ShouldFilterSettingsByUserId()
    {
        // Arrange
        var settingUser1 = new NotificationSetting
        {
            Id = "set-1",
            UserId = TargetUserId,
            DaysBeforeExpiration = 3,
            NotificationTime = new TimeSpan(10, 0, 0)
        };
        var settingUser2 = new NotificationSetting
        {
            Id = "set-2",
            UserId = "other-user",
            DaysBeforeExpiration = 5,
            NotificationTime = new TimeSpan(12, 0, 0)
        };

        // Act
        await _dataSource.SaveSettingAsync(settingUser1);
        await _dataSource.SaveSettingAsync(settingUser2);

        var targetUserResult = await _dataSource.GetSettingsAsync(TargetUserId);

        // Assert
        var singleSetting = Assert.Single(targetUserResult);
        Assert.Equal("set-1", singleSetting.Id);
        Assert.Equal(3, singleSetting.DaysBeforeExpiration);
        Assert.Equal(new TimeSpan(10, 0, 0), singleSetting.NotificationTime);
    }
}