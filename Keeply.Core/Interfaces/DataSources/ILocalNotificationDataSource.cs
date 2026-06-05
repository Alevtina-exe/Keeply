using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.DataSources;

public interface ILocalNotificationDataSource
{
    Task<List<NotificationSetting>> GetSettingsAsync(string userId);
    Task SaveSettingAsync(NotificationSetting setting);
    Task DeleteSettingAsync(string id);
    Task ClearTableAsync();
}