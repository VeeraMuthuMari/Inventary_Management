namespace Inventory.DAL.Interfaces;

public interface IInventoryPostingService
{
    Task PostPurchaseReceiptAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default);

    Task PostPurchaseReturnAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default);

    Task PostSalesDeliveryAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default);

    Task PostSalesReturnAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default);

    Task PostMovementAsync(
        string movementType,
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default);

    Task PostTransferAsync(
        long documentId,
        long sourceWarehouseId,
        long destinationWarehouseId,
        IEnumerable<InventoryTransferLine> lines,
        CancellationToken cancellationToken = default);
}

public sealed class InventoryPostingLine
{
    public long ProductId { get; init; }
    public long WarehouseId { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
}

public sealed class InventoryTransferLine
{
    public long ProductId { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
}
