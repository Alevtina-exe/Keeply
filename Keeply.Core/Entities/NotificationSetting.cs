namespace Keeply.Core.Entities;

public class NotificationSetting
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public int DaysBeforeExpiration { get; set; } 
    public TimeSpan NotificationTime { get; set; } 
}