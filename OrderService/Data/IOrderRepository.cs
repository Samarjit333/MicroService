using OrderService.Models;

namespace OrderService.Data
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(Order order);
        Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId);
    }
}
