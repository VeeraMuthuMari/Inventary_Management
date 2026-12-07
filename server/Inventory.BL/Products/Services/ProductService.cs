using FluentValidation;
using Inventory.BL.Products.DTOs;
using Inventory.BL.Products.Interfaces;
using Inventory.Core.Entities.Products;
using Inventory.Core.Exceptions;
using Inventory.Core.Pagination;
using Inventory.DAL.Products.Interfaces;

namespace Inventory.BL.Products.Services;

public sealed class ProductService(
    IProductRepository repository,
    IValidator<ProductUpsertDto> validator) : IProductService
{
    public async Task<PagedResponse<ProductDto>> GetPagedAsync(
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await repository.GetPagedAsync(request, cancellationToken);
        return new PagedResponse<ProductDto>
        {
            Items = result.Items.Select(Map).ToArray(),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<ProductDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product {id} was not found.");
        return Map(product);
    }

    public async Task<ProductDto> CreateAsync(ProductUpsertDto request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        if (await repository.CodeExistsAsync(request.Code.Trim(), cancellationToken: cancellationToken))
            throw new BusinessException($"Product code '{request.Code.Trim()}' is already in use.");
        var product = new ProductEntity();
        Apply(request, product);
        await repository.AddAsync(product, cancellationToken);
        return Map(product);
    }

    public async Task UpdateAsync(long id, ProductUpsertDto request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        if (await repository.CodeExistsAsync(request.Code.Trim(), id, cancellationToken))
            throw new BusinessException($"Product code '{request.Code.Trim()}' is already in use.");
        var updated = await repository.UpdateAsync(id, ToEntity(request), cancellationToken);
        if (!updated)
            throw new NotFoundException($"Product {id} was not found.");
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var deleted = await repository.DeactivateAsync(id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"Product {id} was not found.");
    }

    private static ProductEntity ToEntity(ProductUpsertDto request)
    {
        var product = new ProductEntity();
        Apply(request, product);
        return product;
    }

    private static void Apply(ProductUpsertDto request, ProductEntity product)
    {
        product.Code = request.Code.Trim();
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.ExtraData = new Dictionary<string, object?>(request.ExtraData);
        product.IsActive = request.IsActive;
    }

    private static ProductDto Map(ProductEntity product) =>
        new()
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            Description = product.Description,
            ExtraData = product.ExtraData,
            CreatedDate = product.CreatedDate,
            UpdatedDate = product.UpdatedDate,
            IsActive = product.IsActive
        };
}
