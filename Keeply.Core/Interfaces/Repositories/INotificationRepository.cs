using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.Repositories;

public interface INotificationRepository
{
    Task<List<NotificationSetting>> GetUserSettingsAsync(string userId);
    Task AddSettingAsync(NotificationSetting setting);
    Task RemoveSettingAsync(string id);
    Task RescheduleAllUpdatesAsync(string userId);
    Task ClearAllSettings();
}