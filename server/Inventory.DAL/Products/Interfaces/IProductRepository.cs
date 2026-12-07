using Inventory.Core.Entities.Products;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Products.Interfaces;

public interface IProductRepository
{
    Task<PagedResponse<ProductEntity>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default);
    Task<ProductEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, long? exceptId = null, CancellationToken cancellationToken = default);
    Task AddAsync(ProductEntity product, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(long id, ProductEntity product, CancellationToken cancellationToken = default);
    Task<bool> DeactivateAsync(long id, CancellationToken cancellationToken = default);
}
