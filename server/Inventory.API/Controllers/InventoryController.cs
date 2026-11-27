using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/inventory")]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service) => _service = service;

    [HttpGet("stock")]
    public async Task<ActionResult<ApiResponse<PagedResponse<StockBalanceDto>>>> Stock(
        [FromQuery] PagedRequest request,
        [FromQuery] long? warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetStockAsync(request, warehouseId, cancellationToken);
        return Ok(ApiResponse<PagedResponse<StockBalanceDto>>.Ok(result));
    }

    [HttpGet("ledger")]
    public async Task<ActionResult<ApiResponse<PagedResponse<StockLedgerDto>>>>
        Ledger(
            [FromQuery] PagedRequest request,
            [FromQuery] long? productId,
            [FromQuery] long? warehouseId,
            CancellationToken cancellationToken)
    {
        var result = await _service.GetLedgerAsync(request, productId, warehouseId, cancellationToken);
        return Ok(ApiResponse<PagedResponse<StockLedgerDto>>.Ok(result));
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<ApiResponse<PagedResponse<StockBalanceDto>>>> LowStock(
        [FromQuery] PagedRequest request,
        [FromQuery] long? warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetLowStockAsync(request, warehouseId, cancellationToken);
        return Ok(ApiResponse<PagedResponse<StockBalanceDto>>.Ok(result));
    }

    [HttpGet("movements")]
    public async Task<ActionResult<ApiResponse<PagedResponse<InventoryMovementDto>>>> Movements(
        [FromQuery] PagedRequest request,
        [FromQuery] string? movementType,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetMovementsAsync(request, movementType, cancellationToken);
        return Ok(ApiResponse<PagedResponse<InventoryMovementDto>>.Ok(result));
    }

    [HttpGet("movements/{id:long}")]
    public async Task<ActionResult<ApiResponse<InventoryMovementDto>>> GetMovement(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetMovementAsync(id, cancellationToken);
        return Ok(ApiResponse<InventoryMovementDto>.Ok(result));
    }

    [HttpPost("movements")]
    public async Task<ActionResult<ApiResponse<InventoryMovementDto>>> CreateMovement(
        [FromBody] InventoryMovementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateMovementAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<InventoryMovementDto>.Ok(result, "Inventory movement created.", 201));
    }

    [HttpPost("movements/{id:long}/post")]
    public async Task<ActionResult<ApiResponse<object>>> PostMovement(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.PostMovementAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Inventory movement posted."));
    }

    [HttpPost("movements/{id:long}/cancel")]
    public async Task<ActionResult<ApiResponse<object>>> CancelMovement(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.CancelMovementAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Inventory movement cancelled."));
    }

    [HttpPost("reservations")]
    public async Task<ActionResult<ApiResponse<object>>> Reserve(
        [FromQuery] long productId,
        [FromQuery] long warehouseId,
        [FromQuery] decimal quantity,
        [FromQuery] string referenceType,
        [FromQuery] long referenceId,
        CancellationToken cancellationToken)
    {
        await _service.ReserveAsync(productId, warehouseId, quantity, referenceType, referenceId, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Stock reserved."));
    }

    [HttpPost("reservations/release")]
    public async Task<ActionResult<ApiResponse<object>>> Release(
        [FromQuery] string referenceType,
        [FromQuery] long referenceId,
        CancellationToken cancellationToken)
    {
        await _service.ReleaseAsync(referenceType, referenceId, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Stock reservation released."));
    }
}
