using NotificationService.Models;

namespace NotificationService.Repositories
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<IEnumerable<Notification>> GetPendingAsync(int maxCount);
        Task UpdateAsync(Notification notification);
        Task<Notification?> GetByIdAsync(Guid id);
    }
}
