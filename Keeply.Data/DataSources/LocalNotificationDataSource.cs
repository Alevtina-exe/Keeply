using Keeply.Data.Entities.Local;
using SQLite;

namespace Keeply.Data.DataSources;

public class LocalNotificationDataSource : ILocalNotificationDataSource
{
    private SQLiteAsyncConnection? _database;
    private readonly IFileService _fileService;

    public LocalNotificationDataSource(IFileService fileService)
    {
        _fileService = fileService;
    }

    private async Task EnsureInitializedAsync()
    {
        if (_database != null) return;
        var dbPath = _fileService.GetDatabasePath("Keeply.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<LocalNotificationSetting>();
    }

    public async Task<List<NotificationSetting>> GetSettingsAsync(string userId)
    {
        await EnsureInitializedAsync();
        var localList = await _database!.Table<LocalNotificationSetting>()
            .Where(s => s.UserId == userId).ToListAsync();

        return localList.Select(s => new NotificationSetting
        {
            Id = s.Id,
            UserId = s.UserId,
            DaysBeforeExpiration = s.DaysBeforeExpiration,
            NotificationTime = TimeSpan.FromTicks(s.NotificationTimeTicks)
        }).ToList();
    }

    public async Task SaveSettingAsync(NotificationSetting setting)
    {
        await EnsureInitializedAsync();
        var local = new LocalNotificationSetting
        {
            Id = setting.Id,
            UserId = setting.UserId,
            DaysBeforeExpiration = setting.DaysBeforeExpiration,
            NotificationTimeTicks = setting.NotificationTime.Ticks
        };
        await _database!.InsertOrReplaceAsync(local);
    }

    public async Task DeleteSettingAsync(string id)
    {
        await EnsureInitializedAsync();
        await _database!.DeleteAsync(new LocalNotificationSetting { Id = id });
    }

    public async Task ClearTableAsync()
    {
        if (_database == null) return;
        await _database.DeleteAllAsync<LocalNotificationSetting>();
    }
}