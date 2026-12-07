using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.BL.Interfaces;

public interface IInventoryService
{
    Task<PagedResponse<StockBalanceDto>> GetStockAsync(PagedRequest request, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<StockLedgerDto>> GetLedgerAsync(PagedRequest request, long? productId, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<StockBalanceDto>> GetLowStockAsync(PagedRequest request, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<InventoryMovementDto>> GetMovementsAsync(PagedRequest request, string? movementType, CancellationToken cancellationToken = default);
    Task<InventoryMovementDto> GetMovementAsync(long id, CancellationToken cancellationToken = default);
    Task<InventoryMovementDto> CreateMovementAsync(InventoryMovementRequest request, CancellationToken cancellationToken = default);
    Task PostMovementAsync(long id, CancellationToken cancellationToken = default);
    Task CancelMovementAsync(long id, CancellationToken cancellationToken = default);
    Task ReserveAsync(long productId, long warehouseId, decimal quantity, string referenceType, long referenceId, CancellationToken cancellationToken = default);
    Task ReleaseAsync(string referenceType, long referenceId, CancellationToken cancellationToken = default);
}

public interface IErpDashboardService
{
    Task<ErpDashboardDto> GetAsync(CancellationToken cancellationToken = default);
}
