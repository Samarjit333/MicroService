namespace NotificationService.DTOs
{
    public class SendNotificationRequest
    {
        public string Recipient { get; set; } = null!;
        public string Channel { get; set; } = "Email"; // "Email" | "Sms" | "Push"
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string? Metadata { get; set; }           // optional JSON
    }
}
