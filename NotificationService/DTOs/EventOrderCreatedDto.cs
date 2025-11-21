namespace NotificationService.DTOs
{
    public class EventOrderCreatedDto
    {
        public Guid OrderId { get; set; }
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
