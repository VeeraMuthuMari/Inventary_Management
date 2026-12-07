using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/accounting")]
public sealed class AccountingController(IAccountingService service) : ControllerBase
{
    [HttpGet("expenses")]
    public async Task<ActionResult<ApiResponse<PagedResponse<ExpenseDto>>>> GetExpenses(
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.GetExpensesAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<ExpenseDto>>.Ok(result));
    }

    [HttpPost("expenses")]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> CreateExpense(
        [FromBody] ExpenseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateExpenseAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ExpenseDto>.Ok(result, "Expense posted.", StatusCodes.Status201Created));
    }

    [HttpGet("payments")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PaymentDto>>>> GetPayments(
        [FromQuery] PagedRequest request,
        [FromQuery] string? partyType,
        CancellationToken cancellationToken)
    {
        var result = await service.GetPaymentsAsync(request, partyType, cancellationToken);
        return Ok(ApiResponse<PagedResponse<PaymentDto>>.Ok(result));
    }

    [HttpPost("payments")]
    public async Task<ActionResult<ApiResponse<PaymentDto>>> CreatePayment(
        [FromBody] PaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreatePaymentAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<PaymentDto>.Ok(result, "Payment posted.", StatusCodes.Status201Created));
    }

    [HttpGet("customer-ledger/{customerId:long}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<LedgerDto>>>> CustomerLedger(
        long customerId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetCustomerLedgerAsync(customerId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<LedgerDto>>.Ok(result));
    }

    [HttpGet("supplier-ledger/{supplierId:long}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<LedgerDto>>>> SupplierLedger(
        long supplierId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetSupplierLedgerAsync(supplierId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<LedgerDto>>.Ok(result));
    }

    [HttpGet("customer-outstanding")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OutstandingDto>>>> CustomerOutstanding(
        CancellationToken cancellationToken)
    {
        var result = await service.GetCustomerOutstandingAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<OutstandingDto>>.Ok(result));
    }

    [HttpGet("supplier-outstanding")]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OutstandingDto>>>> SupplierOutstanding(
        CancellationToken cancellationToken)
    {
        var result = await service.GetSupplierOutstandingAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<OutstandingDto>>.Ok(result));
    }
}
