using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.Core.Exceptions;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class SalesService : ISalesService
{
    private readonly ISalesRepository _repository;
    private readonly IInventoryPostingService _inventoryPosting;
    private readonly IValidator<SalesDocumentRequest> _validator;

    public SalesService(
        ISalesRepository repository,
        IInventoryPostingService inventoryPosting,
        IValidator<SalesDocumentRequest> validator)
    {
        _repository = repository;
        _inventoryPosting = inventoryPosting;
        _validator = validator;
    }

    public Task<PagedResponse<SalesDocumentDto>> GetPagedAsync(
        string? documentType,
        PagedRequest request,
        CancellationToken cancellationToken = default) =>
        _repository.GetPagedAsync(documentType, request, cancellationToken);

    public async Task<SalesDocumentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        await _repository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException("The sales document was not found.");

    public async Task<SalesDocumentDto> CreateAsync(SalesDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var number = await GenerateDocumentNumberAsync(request.DocumentType);
        var id = await _repository.CreateAsync(request, number, cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task UpdateAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        await _repository.UpdateAsync(id, request, cancellationToken);
    }

    public async Task PostAsync(long id, CancellationToken cancellationToken = default)
    {
        var document = await GetByIdAsync(id, cancellationToken);
        await _repository.PostAsync(id, $"{document.DocumentType}-{document.DocumentNumber}", cancellationToken);
    }

    public async Task PostDeliveryAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var document = await GetByIdAsync(id, cancellationToken);
        if (document.DocumentType != "DeliveryChallan")
            throw new BusinessException("Only Delivery Challan documents can post stock delivery.");

        var lines = request.Lines.Select(line => new InventoryPostingLine
        {
            ProductId = line.ProductId,
            WarehouseId = line.WarehouseId ?? document.WarehouseId ?? 0,
            Quantity = line.Quantity,
            UnitCost = line.UnitPrice
        }).ToArray();

        await _inventoryPosting.PostSalesDeliveryAsync(id, lines, cancellationToken);
        await _repository.UpdateDeliveredQuantitiesAsync(id, lines, cancellationToken);
        await _repository.PostAsync(id, $"Delivery-{document.DocumentNumber}", cancellationToken);
    }

    public async Task PostSalesReturnAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var document = await GetByIdAsync(id, cancellationToken);
        if (document.DocumentType != "SalesReturn")
            throw new BusinessException("Only Sales Return documents can post returned stock.");

        var lines = request.Lines.Select(line => new InventoryPostingLine
        {
            ProductId = line.ProductId,
            WarehouseId = line.WarehouseId ?? document.WarehouseId ?? 0,
            Quantity = line.Quantity,
            UnitCost = line.UnitPrice
        }).ToArray();

        await _inventoryPosting.PostSalesReturnAsync(id, lines, cancellationToken);
        await _repository.UpdateReturnedQuantitiesAsync(id, lines, cancellationToken);
        await _repository.PostAsync(id, $"SalesReturn-{document.DocumentNumber}", cancellationToken);
    }

    public async Task CancelAsync(long id, CancellationToken cancellationToken = default)
    {
        var cancelled = await _repository.CancelAsync(id, cancellationToken);
        if (!cancelled)
            throw new BusinessException("The sales document cannot be cancelled.");
    }

    private static Task<string> GenerateDocumentNumberAsync(string documentType)
    {
        var prefix = documentType switch
        {
            "SalesQuotation" => "SQ",
            "SalesOrder" => "SO",
            "DeliveryChallan" => "DC",
            "SalesInvoice" => "SI",
            "SalesReturn" => "SR",
            "CreditNote" => "CN",
            "CustomerReceipt" => "CR",
            _ => "SAL"
        };
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return Task.FromResult($"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{suffix}");
    }
}
