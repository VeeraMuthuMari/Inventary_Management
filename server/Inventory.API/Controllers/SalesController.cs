using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/sales")]
public sealed class SalesController : ControllerBase
{
    private readonly ISalesService _service;

    public SalesController(ISalesService service) => _service = service;

    [HttpGet("documents")]
    public async Task<ActionResult<ApiResponse<PagedResponse<SalesDocumentDto>>>> Get(
        [FromQuery] string? documentType,
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(documentType, request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<SalesDocumentDto>>.Ok(result));
    }

    [HttpGet("documents/{id:long}")]
    public async Task<ActionResult<ApiResponse<SalesDocumentDto>>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SalesDocumentDto>.Ok(result));
    }

    [HttpPost("documents")]
    public async Task<ActionResult<ApiResponse<SalesDocumentDto>>> Create(
        [FromBody] SalesDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<SalesDocumentDto>.Ok(result, "Sales document created.", 201));
    }

    [HttpPut("documents/{id:long}")]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        long id,
        [FromBody] SalesDocumentRequest request,
        CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Sales document updated."));
    }

    [HttpPost("documents/{id:long}/post")]
    public async Task<ActionResult<ApiResponse<object>>> Post(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.PostAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Sales document posted."));
    }

    [HttpPost("documents/{id:long}/delivery-post")]
    public async Task<ActionResult<ApiResponse<object>>> PostDelivery(
        long id,
        [FromBody] SalesDocumentRequest request,
        CancellationToken cancellationToken)
    {
        await _service.PostDeliveryAsync(id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Sales delivery posted to stock."));
    }

    [HttpPost("documents/{id:long}/return-post")]
    public async Task<ActionResult<ApiResponse<object>>> PostReturn(
        long id,
        [FromBody] SalesDocumentRequest request,
        CancellationToken cancellationToken)
    {
        await _service.PostSalesReturnAsync(id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Sales return posted to stock."));
    }

    [HttpPost("documents/{id:long}/cancel")]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.CancelAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Sales document cancelled."));
    }

    [HttpGet("reports/register")]
    public async Task<ActionResult<ApiResponse<PagedResponse<SalesDocumentDto>>>> Register(
        [FromQuery] string? documentType,
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(documentType, request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<SalesDocumentDto>>.Ok(result));
    }
}
