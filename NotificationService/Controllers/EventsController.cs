using Microsoft.AspNetCore.Mvc;
using NotificationService.DTOs;
using NotificationService.DTOs;
using NotificationService.Services;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        public EventsController(INotificationService notificationService) => _notificationService = notificationService;

        [HttpPost("order-created")]
        public async Task<IActionResult> OrderCreated([FromBody] EventOrderCreatedDto ev)
        {
            var req = new SendNotificationRequest
            {
                Recipient = ev.Email,
                Channel = "Email",
                Subject = $"Order {ev.OrderId} confirmed",
                Body = $"Thanks! Your order {ev.OrderId} of {ev.Amount:C} is confirmed.",
                Metadata = System.Text.Json.JsonSerializer.Serialize(ev)
            };

            // system events don't have a user token, pass system user id or null
            var notification = await _notificationService.CreateAndQueueAsync("system", req);
            return Accepted(new { id = notification.Id });
        }
    }
}
