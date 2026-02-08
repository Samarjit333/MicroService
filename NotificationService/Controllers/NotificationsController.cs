using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.DTOs;
using NotificationService.Services;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _svc;

        public NotificationsController(INotificationService svc) => _svc = svc;

        [HttpPost("send")]
        [Authorize]
        public async Task<IActionResult> Send([FromBody] SendNotificationRequest req)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var notification = await _svc.CreateAndQueueAsync(userId, req);
            return Accepted(new { id = notification.Id });
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Get(Guid id, [FromServices] NotificationService.Repositories.INotificationRepository repo)
        {
            var n = await repo.GetByIdAsync(id);
            if (n == null) return NotFound();
            return Ok(n);
        }
    }
}
