namespace Keeply.Data.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly ILocalNotificationDataSource _localNotificationDataSource;
    private readonly ILocalInventoryDataSource _localInventoryDataSource; 
    private readonly INotificationPlatformService _notificationPlatformService;

    public NotificationRepository(
        ILocalNotificationDataSource localNotificationDataSource,
        ILocalInventoryDataSource localInventoryDataSource,
        INotificationPlatformService notificationPlatformService)
    {
        _localNotificationDataSource = localNotificationDataSource;
        _localInventoryDataSource = localInventoryDataSource;
        _notificationPlatformService = notificationPlatformService;
    }

    public async Task<List<NotificationSetting>> GetUserSettingsAsync(string userId)
    {
        return await _localNotificationDataSource.GetSettingsAsync(userId);
    }

    public async Task AddSettingAsync(NotificationSetting setting)
    {
        await _localNotificationDataSource.SaveSettingAsync(setting);
    }

    public async Task RemoveSettingAsync(string id)
    {
        await _localNotificationDataSource.DeleteSettingAsync(id);
        _notificationPlatformService.CancelNotification(id);
    }

    public async Task RescheduleAllUpdatesAsync(string userId)
    {
        var settings = await _localNotificationDataSource.GetSettingsAsync(userId);

        var inventoryItems = (await _localInventoryDataSource.GetInventoryItemsAsync())
            .Where(i => i.UserId == userId && i.ExpiresAt.HasValue)
            .ToList();

        foreach (var setting in settings)
        {
            _notificationPlatformService.CancelNotification(setting.Id);
        }

        foreach (var setting in settings)
        {
            var targetDate = DateTime.Today.AddDays(setting.DaysBeforeExpiration);

            var expiringItems = inventoryItems
                .Where(i => i.ExpiresAt!.Value.Date == targetDate.Date)
                .ToList();

            if (!expiringItems.Any()) continue;

            string title = "Внимание! Истекает срок годности";
            string message = BuildNotificationMessage(expiringItems, setting.DaysBeforeExpiration);

            DateTime alertTime = DateTime.Today.Add(setting.NotificationTime);

            if (alertTime < DateTime.Now)
            {
                alertTime = alertTime.AddDays(1);
            }

            _notificationPlatformService.ScheduleNotification(setting.Id, title, message, alertTime);
        }
    }

    private string BuildNotificationMessage(List<InventoryItem> items, int daysLeft)
    {
        var names = items.Select(i => i.Product?.Name ?? "Продукт").Distinct().ToList();

        const int maxDisplayCount = 3;
        var displayedNames = names.Take(maxDisplayCount).ToList();
        int remainingCount = names.Count - maxDisplayCount;

        string productsString = string.Join(", ", displayedNames);
        string daysWord = GetDaysDeclension(daysLeft);

        if (remainingCount > 0)
        {
            return $"{productsString} и еще {remainingCount} продуктов испортятся через {daysLeft} {daysWord}!";
        }

        return $"{productsString} испортятся через {daysLeft} {daysWord}!";
    }

    private string GetDaysDeclension(int days)
    {
        int mod10 = days % 10;
        int mod100 = days % 100;

        if (mod100 >= 11 && mod100 <= 14) return "дней";
        if (mod10 == 1) return "день";
        if (mod10 >= 2 && mod10 <= 4) return "дня";

        return "дней";
    }

    public async Task ClearAllSettings()
    {
        await _localNotificationDataSource.ClearTableAsync();
    }
}