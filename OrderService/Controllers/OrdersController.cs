using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _repository;

        public OrdersController(IOrderRepository repository)
        {
            _repository = repository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest req)
        {
            var userId = User.FindFirst("sub")?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var order = new Order
            {
                UserId = userId,
                ProductName = req.ProductName,
                Quantity = req.Quantity,
                Price = req.Price
            };

            await _repository.AddOrderAsync(order);

            return Ok(new { message = "Order created", order });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirst("sub")?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var orders = await _repository.GetOrdersByUserAsync(userId);

            return Ok(orders);
        }
    }
}
