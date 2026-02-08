using NotificationService.Models;

namespace NotificationService.Services
{
    public class PushSender : INotificationSender
    {
        public NotificationChannel Channel => NotificationChannel.Push;

        public Task SendAsync(Notification notification, CancellationToken ct = default)
        {
            // Implement FCM/APNs logic here.
            return Task.CompletedTask;
        }
    }
}
