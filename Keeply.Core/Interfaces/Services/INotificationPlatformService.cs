namespace Keeply.Core.Interfaces.Services;

public interface INotificationPlatformService
{
    void ScheduleNotification(string id, string title, string message, DateTime scheduleTime);
    void CancelNotification(string id);
}