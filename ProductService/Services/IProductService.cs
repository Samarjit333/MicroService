using ProductService.DTOs;

namespace ProductService.Services
{
    public interface IProductService
    {
        Task<ProductReadDto?> GetByIdAsync(Guid id);
        Task<ProductReadDto> CreateAsync(ProductCreateDto dto);
        Task<ProductReadDto?> UpdateAsync(Guid id, ProductUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<(IEnumerable<ProductReadDto> Items, int TotalCount)> QueryAsync(ProductQueryParameters qp, CancellationToken ct = default);
    }
}
