using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.Core.Exceptions;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly IInventoryPostingService _postingService;
    private readonly IValidator<InventoryMovementRequest> _validator;

    public InventoryService(
        IInventoryRepository repository,
        IInventoryPostingService postingService,
        IValidator<InventoryMovementRequest> validator)
    {
        _repository = repository;
        _postingService = postingService;
        _validator = validator;
    }

    public Task<PagedResponse<StockBalanceDto>> GetStockAsync(
        PagedRequest request,
        long? warehouseId,
        CancellationToken cancellationToken = default) =>
        _repository.GetStockAsync(request, warehouseId, cancellationToken);

    public Task<PagedResponse<StockLedgerDto>> GetLedgerAsync(
        PagedRequest request,
        long? productId,
        long? warehouseId,
        CancellationToken cancellationToken = default) =>
        _repository.GetLedgerAsync(request, productId, warehouseId, cancellationToken);

    public Task<PagedResponse<StockBalanceDto>> GetLowStockAsync(
        PagedRequest request,
        long? warehouseId,
        CancellationToken cancellationToken = default) =>
        _repository.GetLowStockAsync(request, warehouseId, cancellationToken);

    public Task<PagedResponse<InventoryMovementDto>> GetMovementsAsync(
        PagedRequest request,
        string? movementType,
        CancellationToken cancellationToken = default) =>
        _repository.GetMovementsAsync(request, movementType, cancellationToken);

    public async Task<InventoryMovementDto> GetMovementAsync(long id, CancellationToken cancellationToken = default) =>
        await _repository.GetMovementAsync(id, cancellationToken)
        ?? throw new NotFoundException("The inventory movement was not found.");

    public async Task<InventoryMovementDto> CreateMovementAsync(
        InventoryMovementRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var prefix = request.MovementType switch
        {
            "OpeningStock" => "OS",
            "StockInward" => "SI",
            "StockOutward" => "SO",
            "StockAdjustment" => "SA",
            "StockTransfer" => "ST",
            "WarehouseTransfer" => "WT",
            "BranchTransfer" => "BT",
            "StockReconciliation" => "SR",
            "PhysicalStockVerification" => "PV",
            _ => "INV"
        };
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var documentNumber = $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{suffix}";
        var id = await _repository.CreateMovementAsync(request, documentNumber, cancellationToken);
        return await GetMovementAsync(id, cancellationToken);
    }

    public async Task PostMovementAsync(long id, CancellationToken cancellationToken = default)
    {
        var movement = await GetMovementAsync(id, cancellationToken);
        var isTransfer = movement.MovementType is "StockTransfer" or "WarehouseTransfer" or "BranchTransfer";
        if (isTransfer)
        {
            if (!movement.SourceWarehouseId.HasValue || !movement.DestinationWarehouseId.HasValue)
                throw new BusinessException("Both source and destination warehouses are required.");

            await _postingService.PostTransferAsync(
                id,
                movement.SourceWarehouseId.Value,
                movement.DestinationWarehouseId.Value,
                movement.Lines.Select(line => new InventoryTransferLine
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity,
                    UnitCost = line.UnitCost
                }),
                cancellationToken);
        }
        else
        {
            await _postingService.PostMovementAsync(
                movement.MovementType,
                id,
                movement.Lines.Select(line => new InventoryPostingLine
                {
                    ProductId = line.ProductId,
                    WarehouseId = line.WarehouseId
                        ?? movement.SourceWarehouseId
                        ?? movement.DestinationWarehouseId
                        ?? 0,
                    Quantity = line.Quantity,
                    UnitCost = line.UnitCost
                }),
                cancellationToken);
        }
        await _repository.PostMovementAsync(id, $"{movement.MovementType}-{movement.DocumentNumber}", cancellationToken);
    }

    public async Task CancelMovementAsync(long id, CancellationToken cancellationToken = default)
    {
        var cancelled = await _repository.CancelMovementAsync(id, cancellationToken);
        if (!cancelled)
            throw new BusinessException("The inventory movement cannot be cancelled.");
    }

    public Task ReserveAsync(
        long productId,
        long warehouseId,
        decimal quantity,
        string referenceType,
        long referenceId,
        CancellationToken cancellationToken = default) =>
        _repository.ReserveAsync(productId, warehouseId, quantity, referenceType, referenceId, cancellationToken);

    public Task ReleaseAsync(
        string referenceType,
        long referenceId,
        CancellationToken cancellationToken = default) =>
        _repository.ReleaseAsync(referenceType, referenceId, cancellationToken);
}
