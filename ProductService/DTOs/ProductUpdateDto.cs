using System.ComponentModel.DataAnnotations;

namespace ProductService.DTOs
{
    public class ProductUpdateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
        public int Stock { get; set; }
    }
}
