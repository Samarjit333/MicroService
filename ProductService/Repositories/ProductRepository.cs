using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;
using System.Linq.Expressions;

namespace ProductService.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _db;
        public ProductRepository(ProductDbContext db) => _db = db;

        public async Task AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
        }

        public async Task DeleteAsync(Product product)
        {
            _db.Products.Remove(product);
            await Task.CompletedTask;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();

        public async Task<(IEnumerable<Product> Items, int TotalCount)> QueryAsync(
            string? query, string? category, decimal? priceMin, decimal? priceMax, bool? inStockOnly,
            string? sortBy, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var q = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var tq = query.Trim().ToLower();
                q = q.Where(p => p.Name.ToLower().Contains(tq) || (p.Description ?? "").ToLower().Contains(tq));
            }

            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(p => p.Category == category);

            if (priceMin.HasValue)
                q = q.Where(p => p.Price >= priceMin.Value);

            if (priceMax.HasValue)
                q = q.Where(p => p.Price <= priceMax.Value);

            if (inStockOnly.HasValue && inStockOnly.Value)
                q = q.Where(p => p.Stock > 0);

            // Sorting
            bool desc = false;
            var sort = (sortBy ?? "createdAt").Trim();
            if (sort.StartsWith("-"))
            {
                desc = true;
                sort = sort.Substring(1);
            }

            q = sort.ToLower() switch
            {
                "name" => desc ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),
                "price" => desc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
                "stock" => desc ? q.OrderByDescending(p => p.Stock) : q.OrderBy(p => p.Stock),
                "createdat" => desc ? q.OrderByDescending(p => p.CreatedAt) : q.OrderBy(p => p.CreatedAt),
                _ => q.OrderByDescending(p => p.CreatedAt)
            };

            var total = await q.CountAsync(ct);
            var items = await q.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);
            return (items, total);
        }
    }
}
