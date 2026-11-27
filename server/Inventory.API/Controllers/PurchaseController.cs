using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/purchase")]
public sealed class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _service;

    public PurchaseController(IPurchaseService service) => _service = service;

    [HttpGet("documents")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PurchaseDocumentDto>>>> Get(
        [FromQuery] string? documentType,
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(documentType, request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<PurchaseDocumentDto>>.Ok(result));
    }

    [HttpGet("documents/{id:long}")]
    public async Task<ActionResult<ApiResponse<PurchaseDocumentDto>>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<PurchaseDocumentDto>.Ok(result));
    }

    [HttpPost("documents")]
    public async Task<ActionResult<ApiResponse<PurchaseDocumentDto>>> Create(
        [FromBody] PurchaseDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<PurchaseDocumentDto>.Ok(result, "Purchase document created.", 201));
    }

    [HttpPut("documents/{id:long}")]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        long id,
        [FromBody] PurchaseDocumentRequest request,
        CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Purchase document updated."));
    }

    [HttpPost("documents/{id:long}/post")]
    public async Task<ActionResult<ApiResponse<object>>> Post(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.PostAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Purchase document posted."));
    }

    [HttpPost("documents/{id:long}/grn-post")]
    public async Task<ActionResult<ApiResponse<object>>> PostGrn(
        long id,
        [FromBody] PurchaseDocumentRequest request,
        CancellationToken cancellationToken)
    {
        await _service.PostGrnAsync(id, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Goods Receipt Note posted to stock."));
    }

    [HttpPost("documents/{id:long}/cancel")]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(
        long id,
        CancellationToken cancellationToken)
    {
        await _service.CancelAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Purchase document cancelled."));
    }

    [HttpGet("reports/register")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PurchaseDocumentDto>>>> Register(
        [FromQuery] string? documentType,
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(documentType, request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<PurchaseDocumentDto>>.Ok(result));
    }
}
