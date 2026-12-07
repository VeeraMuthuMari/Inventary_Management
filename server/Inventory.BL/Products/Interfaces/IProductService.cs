using Inventory.BL.Products.DTOs;
using Inventory.Core.Pagination;

namespace Inventory.BL.Products.Interfaces;

public interface IProductService
{
    Task<PagedResponse<ProductDto>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default);
    Task<ProductDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(ProductUpsertDto request, CancellationToken cancellationToken = default);
    Task UpdateAsync(long id, ProductUpsertDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
