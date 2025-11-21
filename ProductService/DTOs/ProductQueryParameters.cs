namespace ProductService.DTOs
{
    public class ProductQueryParameters
    {
        // Paging
        private int _pageSize = 10;
        public int PageNumber { get; set; } = 1;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > 0 && value <= 100) ? value : 10;
        }

        // Search / Filter
        public string? Query { get; set; }               // text search (name/description)
        public string? Category { get; set; }
        public decimal? PriceMin { get; set; }
        public decimal? PriceMax { get; set; }
        public bool? InStockOnly { get; set; }

        // Sorting
        // e.g. "price" or "-price" (- indicates descending)
        public string? SortBy { get; set; } = "createdAt";
    }
}
