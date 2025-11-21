namespace OrderService.Models
{
    public class CreateOrderRequest
    {
        public string ProductName { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
