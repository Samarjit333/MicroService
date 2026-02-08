using AutoMapper;
using ProductService.DTOs;
using ProductService.Models;
using ProductService.Repositories;

namespace ProductService.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IMapper _mapper;
        public ProductService(IProductRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            var model = _mapper.Map<Product>(dto);
            await _repo.AddAsync(model);
            await _repo.SaveChangesAsync();
            return _mapper.Map<ProductReadDto>(model);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<ProductReadDto?> GetByIdAsync(Guid id)
        {
            var p = await _repo.GetByIdAsync(id);
            return p == null ? null : _mapper.Map<ProductReadDto>(p);
        }

        public async Task<(IEnumerable<ProductReadDto> Items, int TotalCount)> QueryAsync(ProductQueryParameters qp, CancellationToken ct = default)
        {
            var (items, total) = await _repo.QueryAsync(qp.Query, qp.Category, qp.PriceMin, qp.PriceMax, qp.InStockOnly, qp.SortBy, qp.PageNumber, qp.PageSize, ct);
            var dtos = items.Select(i => _mapper.Map<ProductReadDto>(i));
            return (dtos, total);
        }

        public async Task<ProductReadDto?> UpdateAsync(Guid id, ProductUpdateDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;
            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(existing);
            await _repo.SaveChangesAsync();
            return _mapper.Map<ProductReadDto>(existing);
        }
    }
}
