using NotificationService.DTOs;
using NotificationService.Models;
using NotificationService.Repositories;

namespace NotificationService.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        public NotificationService(INotificationRepository repo) => _repo = repo;

        public async Task<Notification> CreateAndQueueAsync(string createdByUserId, SendNotificationRequest req)
        {
            var channel = Enum.Parse<NotificationChannel>(req.Channel, true);
            var notification = new Notification
            {
                Recipient = req.Recipient,
                Channel = channel,
                Subject = req.Subject,
                Body = req.Body,
                Metadata = req.Metadata,
                CreatedByUserId = createdByUserId
            };

            await _repo.AddAsync(notification);
            // background worker will pick it up quickly
            return notification;
        }
    }
}
