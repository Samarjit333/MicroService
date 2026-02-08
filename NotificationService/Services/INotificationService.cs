using NotificationService.DTOs;
using NotificationService.Models;

namespace NotificationService.Services
{
    public interface INotificationService
    {
        Task<Notification> CreateAndQueueAsync(string createdByUserId, SendNotificationRequest req);
    }
}
