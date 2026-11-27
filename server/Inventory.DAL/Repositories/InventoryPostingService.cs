using Dapper;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class InventoryPostingService : IInventoryPostingService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryPostingService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public Task PostPurchaseReceiptAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        PostAsync(documentId, "GRN", "Inward", lines, cancellationToken);

    public Task PostPurchaseReturnAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        PostAsync(documentId, "PurchaseReturn", "Outward", lines, cancellationToken);

    public Task PostSalesDeliveryAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        PostAsync(documentId, "SalesDelivery", "Outward", lines, cancellationToken);

    public Task PostSalesReturnAsync(
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        PostAsync(documentId, "SalesReturn", "Inward", lines, cancellationToken);

    public Task PostMovementAsync(
        string movementType,
        long documentId,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default)
    {
        var inward = movementType is "OpeningStock" or "StockInward" or "StockAdjustmentIn" or "StockReconciliation";
        return PostAsync(documentId, movementType, inward ? "Inward" : "Outward", lines, cancellationToken);
    }

    public async Task PostTransferAsync(
        long documentId,
        long sourceWarehouseId,
        long destinationWarehouseId,
        IEnumerable<InventoryTransferLine> lines,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var inserted = await db.ExecuteAsync(
                new CommandDefinition("""
                    INSERT INTO inventory.stock_post
                        (reference_type, reference_id, posting_key)
                    VALUES ('StockTransfer', @documentId, @postingKey)
                    ON CONFLICT (reference_type, reference_id, posting_key) DO NOTHING;
                    """,
                    new { documentId, postingKey = $"StockTransfer-{documentId}" },
                    transaction,
                    cancellationToken: cancellationToken));
            if (inserted != 1)
                throw new InvalidOperationException("Duplicate stock transfer posting.");

            foreach (var line in lines)
            {
                if (line.Quantity <= 0)
                    throw new InvalidOperationException("Transfer quantity must be greater than zero.");

                var source = await db.ExecuteScalarAsync<decimal?>(
                    new CommandDefinition("""
                        SELECT quantity
                        FROM inventory.stock_balance
                        WHERE product_id = @productId AND warehouse_id = @sourceWarehouseId
                        FOR UPDATE;
                        """,
                        new { line.ProductId, sourceWarehouseId },
                        transaction,
                        cancellationToken: cancellationToken));
                if (!source.HasValue || source.Value - line.Quantity < 0)
                    throw new InvalidOperationException($"Insufficient stock for product {line.ProductId}.");

                await PostTransferSideAsync(db, transaction, documentId, line, sourceWarehouseId, -line.Quantity, line.UnitCost, cancellationToken);
                await PostTransferSideAsync(db, transaction, documentId, line, destinationWarehouseId, line.Quantity, line.UnitCost, cancellationToken);
            }
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task PostTransferSideAsync(
        System.Data.IDbConnection db,
        System.Data.IDbTransaction transaction,
        long documentId,
        InventoryTransferLine line,
        long warehouseId,
        decimal quantity,
        decimal unitCost,
        CancellationToken cancellationToken)
    {
        await db.ExecuteAsync(
            new CommandDefinition("""
                INSERT INTO inventory.stock_ledger
                    (product_id, warehouse_id, movement_type, quantity, unit_cost, reference_type, reference_id)
                VALUES (@productId, @warehouseId, @movementType, @quantity, @unitCost, 'StockTransfer', @documentId);
                """,
                new
                {
                    line.ProductId,
                    warehouseId,
                    movementType = quantity >= 0 ? "TransferIn" : "TransferOut",
                    quantity,
                    unitCost,
                    documentId
                },
                transaction,
                cancellationToken: cancellationToken));

        await db.ExecuteAsync(
            new CommandDefinition("""
                INSERT INTO inventory.stock_balance
                    (product_id, warehouse_id, quantity, weighted_average_cost)
                VALUES (@productId, @warehouseId, @quantity, @unitCost)
                ON CONFLICT (product_id, warehouse_id)
                DO UPDATE SET
                    quantity = inventory.stock_balance.quantity + @quantity,
                    weighted_average_cost =
                        CASE WHEN @quantity > 0
                            THEN (inventory.stock_balance.quantity * inventory.stock_balance.weighted_average_cost
                                  + @quantity * @unitCost)
                                  / NULLIF(inventory.stock_balance.quantity + @quantity, 0)
                            ELSE inventory.stock_balance.weighted_average_cost
                        END,
                    updated_date = timezone('utc', now());
                """,
                new { line.ProductId, warehouseId, quantity, unitCost },
                transaction,
                cancellationToken: cancellationToken));
    }

    private async Task PostAsync(
        long documentId,
        string referenceType,
        string ledgerType,
        IEnumerable<InventoryPostingLine> lines,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var inserted = await db.ExecuteAsync(
                new CommandDefinition("""
                    INSERT INTO inventory.stock_post
                        (reference_type, reference_id, posting_key)
                    VALUES (@referenceType, @documentId, @postingKey)
                    ON CONFLICT (reference_type, reference_id, posting_key) DO NOTHING;
                    """,
                    new { referenceType, documentId, postingKey = $"{referenceType}-{ledgerType}" },
                    transaction,
                    cancellationToken: cancellationToken));
            if (inserted != 1)
                throw new InvalidOperationException(
                    $"Duplicate stock posting for {referenceType} document {documentId}.");

            foreach (var line in lines)
            {
                if (line.Quantity <= 0)
                    throw new InvalidOperationException("Stock posting quantity must be greater than zero.");

                var quantityForBalance = ledgerType == "Inward" ? line.Quantity : -line.Quantity;
                if (quantityForBalance < 0)
                {
                    var available = await db.ExecuteScalarAsync<decimal?>(
                        new CommandDefinition("""
                            SELECT quantity
                            FROM inventory.stock_balance
                            WHERE product_id = @productId AND warehouse_id = @warehouseId
                            FOR UPDATE;
                            """,
                            new { line.ProductId, line.WarehouseId },
                            transaction,
                            cancellationToken: cancellationToken));
                    if (!available.HasValue || available.Value + quantityForBalance < 0)
                        throw new InvalidOperationException(
                            $"Insufficient stock for product {line.ProductId} in warehouse {line.WarehouseId}.");
                }
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.stock_ledger
                            (product_id, warehouse_id, movement_type, quantity, unit_cost,
                             reference_type, reference_id)
                        VALUES
                            (@productId, @warehouseId, @movementType, @quantity, @unitCost,
                             @referenceType, @documentId);
                        """,
                        new
                        {
                            line.ProductId,
                            line.WarehouseId,
                            movementType = ledgerType,
                            quantity = quantityForBalance,
                            line.UnitCost,
                            referenceType,
                            documentId
                        },
                        transaction,
                        cancellationToken: cancellationToken));

                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.stock_balance
                            (product_id, warehouse_id, quantity, weighted_average_cost)
                        VALUES (@productId, @warehouseId, @quantity, @unitCost)
                        ON CONFLICT (product_id, warehouse_id)
                        DO UPDATE SET
                            weighted_average_cost =
                                CASE
                                    WHEN @quantity >= 0 THEN
                                        (inventory.stock_balance.quantity * inventory.stock_balance.weighted_average_cost
                                         + @quantity * @unitCost)
                                        / NULLIF(inventory.stock_balance.quantity + @quantity, 0)
                                    ELSE inventory.stock_balance.weighted_average_cost
                                END,
                            quantity = inventory.stock_balance.quantity + @quantity,
                            updated_date = timezone('utc', now());
                        """,
                        new
                        {
                            line.ProductId,
                            line.WarehouseId,
                            quantity = quantityForBalance,
                            line.UnitCost
                        },
                        transaction,
                        cancellationToken: cancellationToken));
            }

            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
