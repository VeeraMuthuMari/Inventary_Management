using System.Data;
using Dapper;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class SalesRepository : ISalesRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IUnitOfWork _unitOfWork;

    public SalesRepository(IDbConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
    {
        _connectionFactory = connectionFactory;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResponse<SalesDocumentDto>> GetPagedAsync(
        string? documentType,
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : $"%{request.Search.Trim()}%";
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.sales_document
                WHERE (@documentType IS NULL OR document_type = @documentType)
                  AND (@search IS NULL OR document_number ILIKE @search);
                """,
                new { documentType, search },
                cancellationToken: cancellationToken));
        var direction = request.SortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
        var rows = await db.QueryAsync<SalesDocumentDto>(
            new CommandDefinition($"""
                SELECT id, document_type AS documenttype, document_number AS documentnumber,
                       document_date AS documentdate, customer_id AS customerid,
                       reference_document_id AS referencedocumentid, branch_id AS branchid,
                       warehouse_id AS warehouseid, status, subtotal,
                       discount_amount AS discountamount, tax_amount AS taxamount,
                       additional_charges AS additionalcharges, grand_total AS grandtotal,
                       received_amount AS receivedamount,
                       GREATEST(grand_total - received_amount, 0) AS outstandingamount,
                       notes, is_posted AS isposted
                FROM inventory.sales_document
                WHERE (@documentType IS NULL OR document_type = @documentType)
                  AND (@search IS NULL OR document_number ILIKE @search)
                ORDER BY id {direction}
                LIMIT @pageSize OFFSET @offset;
                """,
                new
                {
                    documentType,
                    search,
                    pageSize = request.PageSize,
                    offset = (request.PageNumber - 1) * request.PageSize
                },
                cancellationToken: cancellationToken));
        return new PagedResponse<SalesDocumentDto>
        {
            Items = rows.ToArray(),
            TotalCount = count,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<SalesDocumentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var document = await db.QueryFirstOrDefaultAsync<SalesDocumentDto>(
            new CommandDefinition("""
                SELECT id, document_type AS documenttype, document_number AS documentnumber,
                       document_date AS documentdate, customer_id AS customerid,
                       reference_document_id AS referencedocumentid, branch_id AS branchid,
                       warehouse_id AS warehouseid, status, subtotal,
                       discount_amount AS discountamount, tax_amount AS taxamount,
                       additional_charges AS additionalcharges, grand_total AS grandtotal,
                       received_amount AS receivedamount,
                       GREATEST(grand_total - received_amount, 0) AS outstandingamount,
                       notes, is_posted AS isposted
                FROM inventory.sales_document WHERE id = @id;
                """, new { id }, cancellationToken: cancellationToken));
        if (document is null) return null;
        var lines = await db.QueryAsync<SalesDocumentLineDto>(
            new CommandDefinition("""
                SELECT id, product_id AS productid, warehouse_id AS warehouseid,
                       ordered_quantity AS orderedquantity,
                       delivered_quantity AS deliveredquantity,
                       invoiced_quantity AS invoicedquantity,
                       returned_quantity AS returnedquantity,
                       unit_price AS unitprice, discount_percent AS discountpercent,
                       tax_percent AS taxpercent, line_amount AS lineamount
                FROM inventory.sales_document_detail
                WHERE document_id = @id ORDER BY line_number;
                """, new { id }, cancellationToken: cancellationToken));
        return new SalesDocumentDto
        {
            Id = document.Id,
            DocumentType = document.DocumentType,
            DocumentNumber = document.DocumentNumber,
            DocumentDate = document.DocumentDate,
            CustomerId = document.CustomerId,
            ReferenceDocumentId = document.ReferenceDocumentId,
            BranchId = document.BranchId,
            WarehouseId = document.WarehouseId,
            Status = document.Status,
            Subtotal = document.Subtotal,
            DiscountAmount = document.DiscountAmount,
            TaxAmount = document.TaxAmount,
            AdditionalCharges = document.AdditionalCharges,
            GrandTotal = document.GrandTotal,
            ReceivedAmount = document.ReceivedAmount,
            OutstandingAmount = document.OutstandingAmount,
            Notes = document.Notes,
            IsPosted = document.IsPosted,
            Lines = lines.ToArray()
        };
    }

    public async Task<long> CreateAsync(
        SalesDocumentRequest request,
        string documentNumber,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var subtotal = request.Lines.Sum(line =>
                line.Quantity * line.UnitPrice * (1 - line.DiscountPercent / 100m));
            var tax = request.Lines.Sum(line =>
                line.Quantity * line.UnitPrice * (1 - line.DiscountPercent / 100m) * line.TaxPercent / 100m);
            var grandTotal = subtotal + tax + request.AdditionalCharges - request.DiscountAmount;
            var documentId = await db.ExecuteScalarAsync<long>(
                new CommandDefinition("""
                    INSERT INTO inventory.sales_document
                        (document_type, document_number, document_date, customer_id, reference_document_id,
                         branch_id, warehouse_id, status, subtotal, discount_amount, tax_amount,
                         additional_charges, grand_total, received_amount, notes)
                    VALUES (@documentType, @documentNumber, @documentDate, @customerId, @referenceDocumentId,
                            @branchId, @warehouseId, 'Draft', @subtotal, @discountAmount, @taxAmount,
                            @additionalCharges, @grandTotal, @receivedAmount, @notes)
                    RETURNING id;
                    """,
                    new
                    {
                        documentType = request.DocumentType,
                        documentNumber,
                        documentDate = request.DocumentDate,
                        customerId = request.CustomerId,
                        referenceDocumentId = request.ReferenceDocumentId,
                        branchId = request.BranchId,
                        warehouseId = request.WarehouseId,
                        subtotal,
                        discountAmount = request.DiscountAmount,
                        taxAmount = tax,
                        additionalCharges = request.AdditionalCharges,
                        grandTotal,
                        receivedAmount = request.ReceivedAmount,
                        notes = request.Notes
                    },
                    transaction,
                    cancellationToken: cancellationToken));

            var lineNumber = 1;
            foreach (var line in request.Lines)
            {
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.sales_document_detail
                            (document_id, line_number, product_id, warehouse_id, ordered_quantity,
                             delivered_quantity, invoiced_quantity, returned_quantity, unit_price,
                             discount_percent, tax_percent, line_amount)
                        VALUES (@documentId, @lineNumber, @productId, @warehouseId, @orderedQuantity,
                                0, 0, 0, @unitPrice, @discountPercent, @taxPercent, @lineAmount);
                        """,
                        new
                        {
                            documentId,
                            lineNumber,
                            productId = line.ProductId,
                            warehouseId = line.WarehouseId ?? request.WarehouseId,
                            orderedQuantity = line.OrderedQuantity > 0 ? line.OrderedQuantity : line.Quantity,
                            unitPrice = line.UnitPrice,
                            discountPercent = line.DiscountPercent,
                            taxPercent = line.TaxPercent,
                            lineAmount = line.Quantity * line.UnitPrice *
                                         (1 - line.DiscountPercent / 100m) *
                                         (1 + line.TaxPercent / 100m)
                        },
                        transaction,
                        cancellationToken: cancellationToken));
                lineNumber++;
            }
            await _unitOfWork.CommitAsync(cancellationToken);
            return documentId;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var affected = await db.ExecuteAsync(
                new CommandDefinition("""
                    UPDATE inventory.sales_document
                    SET customer_id = @customerId, reference_document_id = @referenceDocumentId,
                        branch_id = @branchId, warehouse_id = @warehouseId,
                        discount_amount = @discountAmount, additional_charges = @additionalCharges,
                        received_amount = @receivedAmount, notes = @notes,
                        updated_date = timezone('utc', now())
                    WHERE id = @id AND is_posted = FALSE;
                    """,
                    new
                    {
                        id,
                        customerId = request.CustomerId,
                        referenceDocumentId = request.ReferenceDocumentId,
                        branchId = request.BranchId,
                        warehouseId = request.WarehouseId,
                        discountAmount = request.DiscountAmount,
                        additionalCharges = request.AdditionalCharges,
                        receivedAmount = request.ReceivedAmount,
                        notes = request.Notes
                    },
                    transaction,
                    cancellationToken: cancellationToken));
            if (affected != 1) throw new InvalidOperationException("The sales document is posted or was not found.");

            await db.ExecuteAsync(
                new CommandDefinition("DELETE FROM inventory.sales_document_detail WHERE document_id = @id;",
                    new { id }, transaction, cancellationToken: cancellationToken));
            var lineNumber = 1;
            foreach (var line in request.Lines)
            {
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.sales_document_detail
                            (document_id, line_number, product_id, warehouse_id, ordered_quantity,
                             delivered_quantity, invoiced_quantity, returned_quantity, unit_price,
                             discount_percent, tax_percent, line_amount)
                        VALUES (@id, @lineNumber, @productId, @warehouseId, @orderedQuantity,
                                0, 0, 0, @unitPrice, @discountPercent, @taxPercent,
                                @orderedQuantity * @unitPrice * (1 - @discountPercent / 100) * (1 + @taxPercent / 100));
                        """,
                        new
                        {
                            id,
                            lineNumber,
                            productId = line.ProductId,
                            warehouseId = line.WarehouseId ?? request.WarehouseId,
                            orderedQuantity = line.OrderedQuantity > 0 ? line.OrderedQuantity : line.Quantity,
                            unitPrice = line.UnitPrice,
                            discountPercent = line.DiscountPercent,
                            taxPercent = line.TaxPercent
                        },
                        transaction,
                        cancellationToken: cancellationToken));
                lineNumber++;
            }
            await _unitOfWork.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> PostAsync(long id, string postingKey, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            var inserted = await db.ExecuteAsync(
                new CommandDefinition("""
                    INSERT INTO inventory.sales_document_post (document_id, posting_key)
                    SELECT @id, @postingKey
                    WHERE EXISTS (SELECT 1 FROM inventory.sales_document WHERE id = @id AND status <> 'Cancelled')
                    ON CONFLICT (document_id, posting_key) DO NOTHING;
                    """, new { id, postingKey }, transaction, cancellationToken: cancellationToken));
            if (inserted != 1) throw new InvalidOperationException("The sales document is already posted or cancelled.");
            await db.ExecuteAsync(
                new CommandDefinition("""
                    UPDATE inventory.sales_document
                    SET is_posted = TRUE, status = 'Posted', posted_date = timezone('utc', now()),
                        updated_date = timezone('utc', now())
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

    public async Task<bool> UpdateDeliveredQuantitiesAsync(
        long id,
        IReadOnlyCollection<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        await UpdateQuantityAsync(id, lines, "delivered_quantity", cancellationToken);

    public async Task<bool> UpdateReturnedQuantitiesAsync(
        long id,
        IReadOnlyCollection<InventoryPostingLine> lines,
        CancellationToken cancellationToken = default) =>
        await UpdateQuantityAsync(id, lines, "returned_quantity", cancellationToken);

    private async Task<bool> UpdateQuantityAsync(
        long id,
        IReadOnlyCollection<InventoryPostingLine> lines,
        string column,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginAsync(cancellationToken);
        var db = _unitOfWork.Transaction.Connection;
        var transaction = _unitOfWork.Transaction.Transaction;
        try
        {
            foreach (var line in lines)
            {
                var sql = $"""
                    UPDATE inventory.sales_document_detail
                    SET {column} = LEAST(ordered_quantity, {column} + @quantity)
                    WHERE document_id = @id AND product_id = @productId;
                    """;
                await db.ExecuteAsync(
                    new CommandDefinition(sql, new { id, line.ProductId, line.Quantity },
                        transaction, cancellationToken: cancellationToken));
            }
            await _unitOfWork.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> CancelAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = (IAsyncDisposable)await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var db = (IDbConnection)connection;
        var affected = await db.ExecuteAsync(
            new CommandDefinition("""
                UPDATE inventory.sales_document
                SET status = 'Cancelled', updated_date = timezone('utc', now())
                WHERE id = @id AND status <> 'Posted';
                """, new { id }, cancellationToken: cancellationToken));
        return affected == 1;
    }
}
