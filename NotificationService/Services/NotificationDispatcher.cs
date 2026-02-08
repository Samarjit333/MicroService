using NotificationService.Models;
using NotificationService.Repositories;

namespace NotificationService.Services
{
    public class NotificationDispatcher
    {
        private readonly IEnumerable<INotificationSender> _senders;
        private readonly INotificationRepository _repo;

        public NotificationDispatcher(IEnumerable<INotificationSender> senders, INotificationRepository repo)
        {
            _senders = senders;
            _repo = repo;
        }

        public async Task DispatchAsync(Notification notification, CancellationToken ct = default)
        {
            var sender = _senders.FirstOrDefault(s => s.Channel == notification.Channel);
            if (sender == null) throw new InvalidOperationException($"No sender registered for {notification.Channel}");

            try
            {
                await sender.SendAsync(notification, ct);
                notification.Status = NotificationStatus.Sent;
                notification.SentAt = DateTime.UtcNow;
            }
            catch (Exception)
            {
                notification.Attempts++;
                notification.Status = notification.Attempts >= 3 ? NotificationStatus.Failed : NotificationStatus.Pending;
                // optionally store last error message in Metadata
            }
            await _repo.UpdateAsync(notification);
        }
    }
}
