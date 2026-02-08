namespace NotificationService.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string Recipient { get; set; } = null!;
        public string Channel { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
