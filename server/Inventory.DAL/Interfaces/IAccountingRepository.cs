using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Interfaces;

public interface IAccountingRepository
{
    Task<PagedResponse<ExpenseDto>> GetExpensesAsync(PagedRequest request, CancellationToken cancellationToken = default);
    Task<ExpenseDto> CreateExpenseAsync(ExpenseRequest request, string expenseNumber, CancellationToken cancellationToken = default);
    Task<PagedResponse<PaymentDto>> GetPaymentsAsync(PagedRequest request, string? partyType, CancellationToken cancellationToken = default);
    Task<PaymentDto> CreatePaymentAsync(PaymentRequest request, string paymentNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LedgerDto>> GetCustomerLedgerAsync(long customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LedgerDto>> GetSupplierLedgerAsync(long supplierId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OutstandingDto>> GetCustomerOutstandingAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OutstandingDto>> GetSupplierOutstandingAsync(CancellationToken cancellationToken = default);
}
