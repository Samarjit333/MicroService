using NotificationService.Models;

namespace NotificationService.Services
{
    public interface INotificationSender
    {
        NotificationChannel Channel { get; }
        Task  SendAsync(Notification notification, CancellationToken ct = default);
    }
}
