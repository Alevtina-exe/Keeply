using SQLite;

namespace Keeply.Data.Entities.Local;

[Table("NotificationSettings")]
public class LocalNotificationSetting
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public int DaysBeforeExpiration { get; set; }
    public long NotificationTimeTicks { get; set; } 
}