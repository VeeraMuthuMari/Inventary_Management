using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.Core.Exceptions;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IInventoryPostingService _inventoryPostingService;
    private readonly IValidator<PurchaseDocumentRequest> _validator;

    public PurchaseService(
        IPurchaseRepository purchaseRepository,
        IInventoryPostingService inventoryPostingService,
        IValidator<PurchaseDocumentRequest> validator)
    {
        _purchaseRepository = purchaseRepository;
        _inventoryPostingService = inventoryPostingService;
        _validator = validator;
    }

    public Task<PagedResponse<PurchaseDocumentDto>> GetPagedAsync(
        string? documentType,
        PagedRequest request,
        CancellationToken cancellationToken = default) =>
        _purchaseRepository.GetPagedAsync(documentType, request, cancellationToken);

    public async Task<PurchaseDocumentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var document = await _purchaseRepository.GetByIdAsync(id, cancellationToken);
        return document ?? throw new NotFoundException("The purchase document was not found.");
    }

    public async Task<PurchaseDocumentDto> CreateAsync(
        PurchaseDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var documentNumber = await GenerateDocumentNumberAsync(request.DocumentType);
        var id = await _purchaseRepository.CreateAsync(request, documentNumber, cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task UpdateAsync(long id, PurchaseDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        await _purchaseRepository.UpdateAsync(id, request, cancellationToken);
    }

    public async Task PostAsync(long id, CancellationToken cancellationToken = default)
    {
        var document = await GetByIdAsync(id, cancellationToken);
        var postingKey = $"{document.DocumentType}-{document.DocumentNumber}";
        await _purchaseRepository.PostAsync(id, postingKey, cancellationToken);
    }

    public async Task PostGrnAsync(long id, PurchaseDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var document = await GetByIdAsync(id, cancellationToken);
        if (document.DocumentType != "GoodsReceiptNote")
            throw new BusinessException("Only Goods Receipt Note documents can post stock.");

        var postingLines = request.Lines.Select(line => new InventoryPostingLine
        {
            ProductId = line.ProductId,
            WarehouseId = line.WarehouseId ?? document.WarehouseId ?? 0,
            Quantity = line.Quantity,
            UnitCost = line.UnitPrice
        }).ToArray();

        await _inventoryPostingService.PostPurchaseReceiptAsync(id, postingLines, cancellationToken);
        await _purchaseRepository.UpdateReceiptQuantitiesAsync(id, postingLines, cancellationToken);
        await _purchaseRepository.PostAsync(id, $"GRN-{document.DocumentNumber}", cancellationToken);
    }

    public async Task CancelAsync(long id, CancellationToken cancellationToken = default)
    {
        var cancelled = await _purchaseRepository.CancelAsync(id, cancellationToken);
        if (!cancelled)
            throw new BusinessException("The purchase document cannot be cancelled.");
    }

    private static Task<string> GenerateDocumentNumberAsync(string documentType)
    {
        var prefix = documentType switch
        {
            "PurchaseRequisition" => "PR",
            "PurchaseOrder" => "PO",
            "GoodsReceiptNote" => "GRN",
            "PurchaseInvoice" => "PI",
            "PurchaseReturn" => "PRT",
            "DebitNote" => "DN",
            "SupplierPayment" => "SP",
            _ => "PUR"
        };
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var number = $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{suffix}";
        return Task.FromResult(number);
    }
}
