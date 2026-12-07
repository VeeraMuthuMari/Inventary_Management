using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.BL.Interfaces;

public interface IAccountingService
{
    Task<PagedResponse<ExpenseDto>> GetExpensesAsync(PagedRequest request, CancellationToken cancellationToken = default);
    Task<ExpenseDto> CreateExpenseAsync(ExpenseRequest request, CancellationToken cancellationToken = default);
    Task<PagedResponse<PaymentDto>> GetPaymentsAsync(PagedRequest request, string? partyType, CancellationToken cancellationToken = default);
    Task<PaymentDto> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LedgerDto>> GetCustomerLedgerAsync(long customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LedgerDto>> GetSupplierLedgerAsync(long supplierId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OutstandingDto>> GetCustomerOutstandingAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OutstandingDto>> GetSupplierOutstandingAsync(CancellationToken cancellationToken = default);
}
