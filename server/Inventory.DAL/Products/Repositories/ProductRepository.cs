using Inventory.Core.Entities.Products;
using Inventory.Core.Pagination;
using Inventory.DAL.Database;
using Inventory.DAL.Products.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Inventory.DAL.Products.Repositories;

public sealed class ProductRepository(InventoryDbContext dbContext) : IProductRepository
{
    public async Task<PagedResponse<ProductEntity>> GetPagedAsync(
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(product =>
                EF.Functions.ILike(product.Code, $"%{search}%") ||
                EF.Functions.ILike(product.Name, $"%{search}%"));
        }

        if (request.IsActive.HasValue)
            query = query.Where(product => product.IsActive == request.IsActive.Value);

        var totalCount = await query.LongCountAsync(cancellationToken);
        var sortDescending = string.Equals(request.SortDirection, "DESC", StringComparison.OrdinalIgnoreCase);
        var orderedQuery = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" when sortDescending => query.OrderByDescending(product => product.Code),
            "code" => query.OrderBy(product => product.Code),
            _ when sortDescending => query.OrderByDescending(product => product.Name),
            _ => query.OrderBy(product => product.Name)
        };
        var offset = (request.PageNumber - 1) * request.PageSize;
        var products = await orderedQuery
            .ThenBy(product => product.Id)
            .Skip(offset)
            .Take(request.PageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResponse<ProductEntity>
        {
            Items = products,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public Task<ProductEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        dbContext.Products.AsNoTracking().SingleOrDefaultAsync(product => product.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(
        string code,
        long? exceptId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.Products.AnyAsync(product =>
            product.Code == code && (!exceptId.HasValue || product.Id != exceptId.Value),
            cancellationToken);

    public async Task AddAsync(ProductEntity product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(long id, ProductEntity product, CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Products.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (existing is null)
            return false;

        existing.Code = product.Code;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.ExtraData = product.ExtraData;
        existing.IsActive = product.IsActive;
        existing.UpdatedBy = product.UpdatedBy;
        existing.UpdatedDate = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeactivateAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (product is null)
            return false;

        product.IsActive = false;
        product.UpdatedDate = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
