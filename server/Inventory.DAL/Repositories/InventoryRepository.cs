using System.Data;
using Dapper;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryRepository(IDbConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
    {
        _connectionFactory = connectionFactory;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<long> CreateMovementAsync(
        InventoryMovementRequest request,
        string documentNumber,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var id = await db.ExecuteScalarAsync<long>(
                new CommandDefinition("""
                    INSERT INTO inventory.inventory_movement
                        (document_number, movement_type, movement_date, source_warehouse_id,
                         destination_warehouse_id, branch_id, status, notes)
                    VALUES (@documentNumber, @movementType, @movementDate, @sourceWarehouseId,
                            @destinationWarehouseId, @branchId, 'Draft', @notes)
                    RETURNING id;
                    """,
                    new
                    {
                        documentNumber,
                        movementType = request.MovementType,
                        movementDate = request.MovementDate,
                        sourceWarehouseId = request.SourceWarehouseId,
                        destinationWarehouseId = request.DestinationWarehouseId,
                        branchId = request.BranchId,
                        notes = request.Notes
                    },
                    transaction,
                    cancellationToken: cancellationToken));
            var lineNumber = 1;
            foreach (var line in request.Lines)
            {
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.inventory_movement_detail
                            (document_id, line_number, product_id, warehouse_id, quantity, unit_cost)
                        VALUES (@id, @lineNumber, @productId, @warehouseId, @quantity, @unitCost);
                        """,
                        new
                        {
                            id,
                            lineNumber,
                            productId = line.ProductId,
                            warehouseId = line.WarehouseId ?? request.SourceWarehouseId ?? request.DestinationWarehouseId,
                            quantity = line.Quantity,
                            unitCost = line.UnitCost
                        },
                        transaction,
                        cancellationToken: cancellationToken));
                lineNumber++;
            }
            await _unitOfWork.CommitAsync(cancellationToken);
            return id;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> PostMovementAsync(
        long id,
        string postingKey,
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
                    SELECT 'InventoryMovement', @id, @postingKey
                    WHERE EXISTS (
                        SELECT 1 FROM inventory.inventory_movement
                        WHERE id = @id AND status <> 'Cancelled'
                    )
                    ON CONFLICT (reference_type, reference_id, posting_key) DO NOTHING;
                    """, new { id, postingKey }, transaction, cancellationToken: cancellationToken));
            if (inserted != 1)
                throw new InvalidOperationException("This inventory movement is already posted or cancelled.");

            await db.ExecuteAsync(
                new CommandDefinition("""
                    UPDATE inventory.inventory_movement
                    SET is_posted = TRUE, status = 'Posted', updated_date = timezone('utc', now())
                    WHERE id = @id;
                    """, new { id }, transaction, cancellationToken: cancellationToken));
            await _unitOfWork.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> CancelMovementAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var affected = await db.ExecuteAsync(
            new CommandDefinition("""
                UPDATE inventory.inventory_movement
                SET status = 'Cancelled', updated_date = timezone('utc', now())
                WHERE id = @id AND status <> 'Posted';
                """, new { id }, cancellationToken: cancellationToken));
        return affected == 1;
    }

    public async Task ReserveAsync(
        long productId,
        long warehouseId,
        decimal quantity,
        string referenceType,
        long referenceId,
        CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var available = await db.ExecuteScalarAsync<decimal?>(
                new CommandDefinition("""
                    SELECT quantity
                    FROM inventory.stock_balance
                    WHERE product_id = @productId AND warehouse_id = @warehouseId
                    FOR UPDATE;
                    """, new { productId, warehouseId }, transaction, cancellationToken: cancellationToken));
            if (!available.HasValue || available.Value - quantity < 0)
                throw new InvalidOperationException("Insufficient stock to create reservation.");

            await db.ExecuteAsync(
                new CommandDefinition("""
                    INSERT INTO inventory.stock_reservation
                        (product_id, warehouse_id, quantity, reference_type, reference_id)
                    VALUES (@productId, @warehouseId, @quantity, @referenceType, @referenceId)
                    ON CONFLICT (reference_type, reference_id, product_id, warehouse_id)
                    DO UPDATE SET quantity = inventory.stock_reservation.quantity + @quantity,
                                  status = 'Reserved';
                    """,
                    new { productId, warehouseId, quantity, referenceType, referenceId },
                    transaction,
                    cancellationToken: cancellationToken));
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task ReleaseAsync(
        string referenceType,
        long referenceId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        await db.ExecuteAsync(
            new CommandDefinition("""
                UPDATE inventory.stock_reservation
                SET status = 'Released'
                WHERE reference_type = @referenceType AND reference_id = @referenceId;
                """, new { referenceType, referenceId }, cancellationToken: cancellationToken));
    }

    public async Task<PagedResponse<StockBalanceDto>> GetStockAsync(
        PagedRequest request,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : $"%{request.Search.Trim()}%";
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.stock_balance sb
                WHERE (@warehouseId IS NULL OR sb.warehouse_id = @warehouseId)
                  AND @search IS NULL;
                """, new { warehouseId, search }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<StockBalanceDto>(
            new CommandDefinition("""
                SELECT product_id AS productid, warehouse_id AS warehouseid,
                       quantity, weighted_average_cost AS weightedaveragecost
                FROM inventory.stock_balance
                WHERE @warehouseId IS NULL OR warehouse_id = @warehouseId
                ORDER BY product_id, warehouse_id
                LIMIT @pageSize OFFSET @offset;
                """,
                new { warehouseId, pageSize = request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<StockBalanceDto>
        {
            Items = rows.ToArray(),
            TotalCount = count,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<PagedResponse<StockLedgerDto>> GetLedgerAsync(
        PagedRequest request,
        long? productId,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.stock_ledger
                WHERE (@productId IS NULL OR product_id = @productId)
                  AND (@warehouseId IS NULL OR warehouse_id = @warehouseId);
                """, new { productId, warehouseId }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<StockLedgerDto>(
            new CommandDefinition("""
                SELECT id, product_id AS productid, warehouse_id AS warehouseid,
                       movement_type AS movementtype, quantity, unit_cost AS unitcost,
                       reference_type AS referencetype, reference_id AS referenceid,
                       created_date AS createddate
                FROM inventory.stock_ledger
                WHERE (@productId IS NULL OR product_id = @productId)
                  AND (@warehouseId IS NULL OR warehouse_id = @warehouseId)
                ORDER BY id DESC
                LIMIT @pageSize OFFSET @offset;
                """,
                new { productId, warehouseId, pageSize = request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<StockLedgerDto>
        {
            Items = rows.ToArray(),
            TotalCount = count,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<PagedResponse<StockBalanceDto>> GetLowStockAsync(
        PagedRequest request,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.stock_balance sb
                JOIN inventory.product_reorder_level rl
                  ON rl.product_id = sb.product_id AND rl.warehouse_id = sb.warehouse_id
                WHERE sb.quantity <= rl.minimum_quantity
                  AND (@warehouseId IS NULL OR sb.warehouse_id = @warehouseId);
                """, new { warehouseId }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<StockBalanceDto>(
            new CommandDefinition("""
                SELECT sb.product_id AS productid, sb.warehouse_id AS warehouseid,
                       sb.quantity, sb.weighted_average_cost AS weightedaveragecost
                FROM inventory.stock_balance sb
                JOIN inventory.product_reorder_level rl
                  ON rl.product_id = sb.product_id AND rl.warehouse_id = sb.warehouse_id
                WHERE sb.quantity <= rl.minimum_quantity
                  AND (@warehouseId IS NULL OR sb.warehouse_id = @warehouseId)
                ORDER BY sb.quantity
                LIMIT @pageSize OFFSET @offset;
                """,
                new { warehouseId, pageSize = request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<StockBalanceDto>
        {
            Items = rows.ToArray(),
            TotalCount = count,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<PagedResponse<InventoryMovementDto>> GetMovementsAsync(
        PagedRequest request,
        string? movementType,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.inventory_movement
                WHERE @movementType IS NULL OR movement_type = @movementType;
                """, new { movementType }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<InventoryMovementDto>(
            new CommandDefinition("""
                SELECT id, document_number AS documentnumber, movement_type AS movementtype,
                       movement_date AS movementdate, source_warehouse_id AS sourcewarehouseid,
                       destination_warehouse_id AS destinationwarehouseid, branch_id AS branchid,
                       status, notes, is_posted AS isposted
                FROM inventory.inventory_movement
                WHERE @movementType IS NULL OR movement_type = @movementType
                ORDER BY id DESC
                LIMIT @pageSize OFFSET @offset;
                """,
                new { movementType, pageSize = request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<InventoryMovementDto>
        {
            Items = rows.ToArray(),
            TotalCount = count,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<InventoryMovementDto?> GetMovementAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var movement = await db.QueryFirstOrDefaultAsync<InventoryMovementDto>(
            new CommandDefinition("""
                SELECT id, document_number AS documentnumber, movement_type AS movementtype,
                       movement_date AS movementdate, source_warehouse_id AS sourcewarehouseid,
                       destination_warehouse_id AS destinationwarehouseid, branch_id AS branchid,
                       status, notes, is_posted AS isposted
                FROM inventory.inventory_movement WHERE id = @id;
                """, new { id }, cancellationToken: cancellationToken));
        if (movement is null) return null;
        var lines = await db.QueryAsync<InventoryMovementLineDto>(
            new CommandDefinition("""
                SELECT id, product_id AS productid, warehouse_id AS warehouseid,
                       quantity, unit_cost AS unitcost
                FROM inventory.inventory_movement_detail
                WHERE document_id = @id ORDER BY line_number;
                """, new { id }, cancellationToken: cancellationToken));
        return new InventoryMovementDto
        {
            Id = movement.Id,
            DocumentNumber = movement.DocumentNumber,
            MovementType = movement.MovementType,
            MovementDate = movement.MovementDate,
            SourceWarehouseId = movement.SourceWarehouseId,
            DestinationWarehouseId = movement.DestinationWarehouseId,
            BranchId = movement.BranchId,
            Status = movement.Status,
            Notes = movement.Notes,
            IsPosted = movement.IsPosted,
            Lines = lines.ToArray()
        };
    }
}
