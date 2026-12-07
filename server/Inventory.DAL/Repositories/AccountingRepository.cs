using Dapper;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Database;
using Inventory.DAL.Interfaces;

namespace Inventory.DAL.Repositories;

public sealed class AccountingRepository(IDatabaseContext databaseContext, IUnitOfWork unitOfWork) : IAccountingRepository
{
    public async Task<PagedResponse<ExpenseDto>> GetExpensesAsync(PagedRequest request, CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : $"%{request.Search.Trim()}%";
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.expense
                WHERE @search IS NULL
                   OR expense_number ILIKE @search
                   OR COALESCE(description, '') ILIKE @search;
                """, new { search }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<ExpenseDto>(
            new CommandDefinition("""
                SELECT id, expense_number AS expensenumber, expense_date AS expensedate,
                       category_id AS categoryid, branch_id AS branchid, description,
                       amount, payment_mode AS paymentmode, reference_number AS referencenumber, status
                FROM inventory.expense
                WHERE @search IS NULL
                   OR expense_number ILIKE @search
                   OR COALESCE(description, '') ILIKE @search
                ORDER BY expense_date DESC, id DESC
                LIMIT @pageSize OFFSET @offset;
                """, new { search, request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<ExpenseDto> { Items = rows.ToArray(), TotalCount = count, PageNumber = request.PageNumber, PageSize = request.PageSize };
    }

    public async Task<ExpenseDto> CreateExpenseAsync(ExpenseRequest request, string expenseNumber, CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var id = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                INSERT INTO inventory.expense
                    (expense_number, expense_date, category_id, branch_id, description,
                     amount, payment_mode, reference_number, attachment_url)
                VALUES (@expenseNumber, @expenseDate, @categoryId, @branchId, @description,
                        @amount, @paymentMode, @referenceNumber, @attachmentUrl)
                RETURNING id;
                """, new
                {
                    expenseNumber,
                    request.ExpenseDate,
                    request.CategoryId,
                    request.BranchId,
                    request.Description,
                    request.Amount,
                    request.PaymentMode,
                    request.ReferenceNumber,
                    request.AttachmentUrl
                }, cancellationToken: cancellationToken));
        return new ExpenseDto
        {
            Id = id,
            ExpenseNumber = expenseNumber,
            ExpenseDate = request.ExpenseDate,
            CategoryId = request.CategoryId,
            BranchId = request.BranchId,
            Description = request.Description,
            Amount = request.Amount,
            PaymentMode = request.PaymentMode,
            ReferenceNumber = request.ReferenceNumber
        };
    }

    public async Task<PagedResponse<PaymentDto>> GetPaymentsAsync(PagedRequest request, string? partyType, CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : $"%{request.Search.Trim()}%";
        var count = await db.ExecuteScalarAsync<long>(
            new CommandDefinition("""
                SELECT COUNT(*) FROM inventory.payment
                WHERE (@partyType IS NULL OR party_type = @partyType)
                  AND (@search IS NULL OR payment_number ILIKE @search OR COALESCE(transaction_reference, '') ILIKE @search);
                """, new { partyType, search }, cancellationToken: cancellationToken));
        var rows = await db.QueryAsync<PaymentDto>(
            new CommandDefinition("""
                SELECT id, payment_number AS paymentnumber, party_type AS partytype,
                       party_id AS partyid, document_id AS documentid,
                       payment_date AS paymentdate, payment_mode AS paymentmode,
                       transaction_reference AS transactionreference, amount, status
                FROM inventory.payment
                WHERE (@partyType IS NULL OR party_type = @partyType)
                  AND (@search IS NULL OR payment_number ILIKE @search OR COALESCE(transaction_reference, '') ILIKE @search)
                ORDER BY payment_date DESC, id DESC
                LIMIT @pageSize OFFSET @offset;
                """, new { partyType, search, request.PageSize, offset = (request.PageNumber - 1) * request.PageSize },
                cancellationToken: cancellationToken));
        return new PagedResponse<PaymentDto> { Items = rows.ToArray(), TotalCount = count, PageNumber = request.PageNumber, PageSize = request.PageSize };
    }

    public async Task<PaymentDto> CreatePaymentAsync(PaymentRequest request, string paymentNumber, CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginAsync(cancellationToken);
        var db = unitOfWork.Transaction.Connection;
        var transaction = unitOfWork.Transaction.Transaction;
        try
        {
            if (request.Amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.Amount), "Payment amount must be greater than zero.");

            var id = await db.ExecuteScalarAsync<long>(
                new CommandDefinition("""
                    INSERT INTO inventory.payment
                        (payment_number, party_type, party_id, document_id, payment_date,
                         payment_mode, transaction_reference, amount, remarks)
                    VALUES (@paymentNumber, @partyType, @partyId, @documentId, @paymentDate,
                            @paymentMode, @transactionReference, @amount, @remarks)
                    RETURNING id;
                    """, new
                    {
                        paymentNumber,
                        request.PartyType,
                        request.PartyId,
                        request.DocumentId,
                        request.PaymentDate,
                        request.PaymentMode,
                        request.TransactionReference,
                        request.Amount,
                        request.Remarks
                    }, transaction, cancellationToken: cancellationToken));

            if (string.Equals(request.PartyType, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.customer_ledger
                            (customer_id, document_id, entry_type, debit_amount, credit_amount, description)
                        VALUES (@partyId, @documentId, 'Payment', 0, @amount, @remarks);
                        UPDATE inventory.sales_document
                        SET received_amount = received_amount + @amount,
                            balance_amount = GREATEST(0, grand_total - received_amount - @amount),
                            updated_date = timezone('utc', now())
                        WHERE id = @documentId;
                        """, new { request.PartyId, request.DocumentId, request.Amount, request.Remarks },
                        transaction, cancellationToken: cancellationToken));
            }
            else
            {
                await db.ExecuteAsync(
                    new CommandDefinition("""
                        INSERT INTO inventory.supplier_ledger
                            (supplier_id, document_id, entry_type, debit_amount, credit_amount, description)
                        VALUES (@partyId, @documentId, 'Payment', 0, @amount, @remarks);
                        UPDATE inventory.purchase_document
                        SET paid_amount = paid_amount + @amount,
                            balance_amount = GREATEST(0, grand_total - paid_amount - @amount),
                            updated_date = timezone('utc', now())
                        WHERE id = @documentId;
                        """, new { request.PartyId, request.DocumentId, request.Amount, request.Remarks },
                        transaction, cancellationToken: cancellationToken));
            }

            await unitOfWork.CommitAsync(cancellationToken);
            return new PaymentDto
            {
                Id = id,
                PaymentNumber = paymentNumber,
                PartyType = request.PartyType,
                PartyId = request.PartyId,
                DocumentId = request.DocumentId,
                PaymentDate = request.PaymentDate,
                PaymentMode = request.PaymentMode,
                TransactionReference = request.TransactionReference,
                Amount = request.Amount
            };
        }
        catch
        {
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyCollection<LedgerDto>> GetCustomerLedgerAsync(long customerId, CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var rows = await db.QueryAsync<LedgerDto>(
            new CommandDefinition("""
                SELECT id, customer_id AS partyid, document_id AS documentid,
                       entry_type AS entrytype, debit_amount AS debitamount,
                       credit_amount AS creditamount, description,
                       entry_date AS entrydate
                FROM inventory.customer_ledger WHERE customer_id = @customerId
                ORDER BY entry_date DESC, id DESC;
                """, new { customerId }, cancellationToken: cancellationToken));
        return rows.ToArray();
    }

    public async Task<IReadOnlyCollection<LedgerDto>> GetSupplierLedgerAsync(long supplierId, CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var rows = await db.QueryAsync<LedgerDto>(
            new CommandDefinition("""
                SELECT id, supplier_id AS partyid, document_id AS documentid,
                       entry_type AS entrytype, debit_amount AS debitamount,
                       credit_amount AS creditamount, description,
                       entry_date AS entrydate
                FROM inventory.supplier_ledger WHERE supplier_id = @supplierId
                ORDER BY entry_date DESC, id DESC;
                """, new { supplierId }, cancellationToken: cancellationToken));
        return rows.ToArray();
    }

    public async Task<IReadOnlyCollection<OutstandingDto>> GetCustomerOutstandingAsync(CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var rows = await db.QueryAsync<OutstandingDto>(
            new CommandDefinition("""
                SELECT c.id AS partyid, c.code AS partycode, c.name AS partyname,
                       GREATEST(0, COALESCE(SUM(s.grand_total - s.received_amount), c.opening_balance)) AS outstandingamount
                FROM inventory.customer c
                LEFT JOIN inventory.sales_document s
                  ON s.customer_id = c.id AND s.document_type = 'SalesInvoice' AND s.is_posted
                WHERE c.is_active
                GROUP BY c.id, c.code, c.name, c.opening_balance
                HAVING GREATEST(0, COALESCE(SUM(s.grand_total - s.received_amount), c.opening_balance)) > 0
                ORDER BY outstandingamount DESC;
                """, cancellationToken: cancellationToken));
        return rows.ToArray();
    }

    public async Task<IReadOnlyCollection<OutstandingDto>> GetSupplierOutstandingAsync(CancellationToken cancellationToken = default)
    {
        var db = databaseContext.Db;
        var rows = await db.QueryAsync<OutstandingDto>(
            new CommandDefinition("""
                SELECT s.id AS partyid, s.code AS partycode, s.name AS partyname,
                       GREATEST(0, COALESCE(SUM(p.grand_total - p.paid_amount), s.opening_balance)) AS outstandingamount
                FROM inventory.supplier s
                LEFT JOIN inventory.purchase_document p
                  ON p.supplier_id = s.id AND p.document_type = 'PurchaseInvoice' AND p.is_posted
                WHERE s.is_active
                GROUP BY s.id, s.code, s.name, s.opening_balance
                HAVING GREATEST(0, COALESCE(SUM(p.grand_total - p.paid_amount), s.opening_balance)) > 0
                ORDER BY outstandingamount DESC;
                """, cancellationToken: cancellationToken));
        return rows.ToArray();
    }
}
