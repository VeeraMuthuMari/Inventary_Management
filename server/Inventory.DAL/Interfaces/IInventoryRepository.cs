using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Interfaces;

public interface IInventoryRepository
{
    Task<PagedResponse<StockBalanceDto>> GetStockAsync(PagedRequest request, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<StockLedgerDto>> GetLedgerAsync(PagedRequest request, long? productId, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<StockBalanceDto>> GetLowStockAsync(PagedRequest request, long? warehouseId, CancellationToken cancellationToken = default);
    Task<PagedResponse<InventoryMovementDto>> GetMovementsAsync(PagedRequest request, string? movementType, CancellationToken cancellationToken = default);
    Task<InventoryMovementDto?> GetMovementAsync(long id, CancellationToken cancellationToken = default);
    Task<long> CreateMovementAsync(InventoryMovementRequest request, string documentNumber, CancellationToken cancellationToken = default);
    Task<bool> PostMovementAsync(long id, string postingKey, CancellationToken cancellationToken = default);
    Task<bool> CancelMovementAsync(long id, CancellationToken cancellationToken = default);
    Task ReserveAsync(long productId, long warehouseId, decimal quantity, string referenceType, long referenceId, CancellationToken cancellationToken = default);
    Task ReleaseAsync(string referenceType, long referenceId, CancellationToken cancellationToken = default);
}

public interface IErpDashboardRepository
{
    Task<ErpDashboardDto> GetAsync(CancellationToken cancellationToken = default);
}
