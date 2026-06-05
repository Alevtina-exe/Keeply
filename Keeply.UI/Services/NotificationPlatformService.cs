using Keeply.Core.Interfaces.Services;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;

namespace Keeply.UI.Services;

public class NotificationPlatformService : INotificationPlatformService
{
    public void ScheduleNotification(string id, string title, string message, DateTime scheduleTime)
    {
        int notificationId = Math.Abs(id.GetHashCode());

        var request = new NotificationRequest
        {
            NotificationId = notificationId,
            Title = title,
            Description = message,
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = scheduleTime,
                NotifyRepeatInterval = TimeSpan.Zero
            }
        };

#if ANDROID
        request.Android = new Plugin.LocalNotification.Core.Models.AndroidOption.AndroidOptions
        {
            LaunchAppWhenTapped = true
        };
#endif

#if IOS
        request.iOS = new iOSOptions
        {
            SetBadgeCount = true
        };
#endif

        LocalNotificationCenter.Current.Show(request);
    }

    public void CancelNotification(string id)
    {
        int notificationId = Math.Abs(id.GetHashCode());
        LocalNotificationCenter.Current.Cancel(notificationId);
    }
}