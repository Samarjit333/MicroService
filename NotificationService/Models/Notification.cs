using System.ComponentModel.DataAnnotations;

namespace NotificationService.Models
{
    public enum NotificationChannel { Email, Sms, Push }
    public enum NotificationStatus { Pending, Sent, Failed }

    public class Notification
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Recipient { get; set; } = null!;   // email or phone or device token
        public NotificationChannel Channel { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
        public int Attempts { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; set; }
        public string? Metadata { get; set; }             // JSON for any extra (order id etc.)
        public string? CreatedByUserId { get; set; }      // optional linking to user (sub claim)
    }
}
