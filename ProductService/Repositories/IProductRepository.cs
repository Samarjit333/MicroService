using ProductService.Models;

namespace ProductService.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<(IEnumerable<Product> Items, int TotalCount)> QueryAsync(
            string? query, string? category, decimal? priceMin, decimal? priceMax, bool? inStockOnly,
            string? sortBy, int pageNumber, int pageSize, CancellationToken ct = default);
        Task SaveChangesAsync();
    }
}
