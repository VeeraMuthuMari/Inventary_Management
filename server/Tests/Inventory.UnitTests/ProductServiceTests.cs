using FluentValidation;
using Inventory.BL.Products.DTOs;
using Inventory.BL.Products.Services;
using Inventory.BL.Products.Validators;
using Inventory.Core.Entities.Products;
using Inventory.Core.Exceptions;
using Inventory.Core.Pagination;
using Inventory.DAL.Products.Interfaces;

namespace Inventory.UnitTests;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_trims_fields_and_persists_entity()
    {
        var repository = new InMemoryProductRepository();
        var service = CreateService(repository);

        var result = await service.CreateAsync(new ProductUpsertDto
        {
            Code = " SKU-01 ",
            Name = " Sample item ",
            ExtraData = new Dictionary<string, object?> { ["retailPrice"] = 12.5m }
        });

        Assert.Equal("SKU-01", result.Code);
        Assert.Equal("Sample item", result.Name);
        Assert.Equal(12.5m, repository.Items.Single().ExtraData["retailPrice"]);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_code()
    {
        var repository = new InMemoryProductRepository();
        repository.Items.Add(new ProductEntity { Code = "SKU-01", Name = "Existing" });
        var service = CreateService(repository);

        await Assert.ThrowsAsync<BusinessException>(() => service.CreateAsync(new ProductUpsertDto
        {
            Code = "SKU-01",
            Name = "Duplicate"
        }));
        Assert.Single(repository.Items);
    }

    private static ProductService CreateService(InMemoryProductRepository repository) =>
        new(repository, new ProductUpsertValidator());

    private sealed class InMemoryProductRepository : IProductRepository
    {
        public List<ProductEntity> Items { get; } = [];

        public Task<PagedResponse<ProductEntity>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResponse<ProductEntity>
            {
                Items = Items,
                TotalCount = Items.Count,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            });

        public Task<ProductEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(item => item.Id == id));

        public Task<bool> CodeExistsAsync(string code, long? exceptId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(item => item.Code == code && item.Id != exceptId));

        public Task AddAsync(ProductEntity product, CancellationToken cancellationToken = default)
        {
            product.Id = Items.Count + 1;
            Items.Add(product);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(long id, ProductEntity product, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(item => item.Id == id));

        public Task<bool> DeactivateAsync(long id, CancellationToken cancellationToken = default)
        {
            var item = Items.SingleOrDefault(product => product.Id == id);
            if (item is null)
                return Task.FromResult(false);
            item.IsActive = false;
            return Task.FromResult(true);
        }
    }
}
