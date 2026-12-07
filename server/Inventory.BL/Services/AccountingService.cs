using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class AccountingService(IAccountingRepository repository) : IAccountingService
{
    public Task<PagedResponse<ExpenseDto>> GetExpensesAsync(PagedRequest request, CancellationToken cancellationToken = default) =>
        repository.GetExpensesAsync(request, cancellationToken);

    public Task<ExpenseDto> CreateExpenseAsync(ExpenseRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "Expense amount must be greater than zero.");
        var number = $"EXP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".ToUpperInvariant()[..20];
        return repository.CreateExpenseAsync(request, number, cancellationToken);
    }

    public Task<PagedResponse<PaymentDto>> GetPaymentsAsync(PagedRequest request, string? partyType, CancellationToken cancellationToken = default) =>
        repository.GetPaymentsAsync(request, partyType, cancellationToken);

    public Task<PaymentDto> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "Payment amount must be greater than zero.");
        if (!string.Equals(request.PartyType, "Customer", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(request.PartyType, "Supplier", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Party type must be Customer or Supplier.", nameof(request.PartyType));
        var prefix = request.PartyType == "Customer" ? "RCPT" : "PYMT";
        var number = $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".ToUpperInvariant()[..20];
        return repository.CreatePaymentAsync(request, number, cancellationToken);
    }

    public Task<IReadOnlyCollection<LedgerDto>> GetCustomerLedgerAsync(long customerId, CancellationToken cancellationToken = default) =>
        repository.GetCustomerLedgerAsync(customerId, cancellationToken);

    public Task<IReadOnlyCollection<LedgerDto>> GetSupplierLedgerAsync(long supplierId, CancellationToken cancellationToken = default) =>
        repository.GetSupplierLedgerAsync(supplierId, cancellationToken);

    public Task<IReadOnlyCollection<OutstandingDto>> GetCustomerOutstandingAsync(CancellationToken cancellationToken = default) =>
        repository.GetCustomerOutstandingAsync(cancellationToken);

    public Task<IReadOnlyCollection<OutstandingDto>> GetSupplierOutstandingAsync(CancellationToken cancellationToken = default) =>
        repository.GetSupplierOutstandingAsync(cancellationToken);
}
