using Inventory.BL.DTOs;
using Inventory.BL.Interfaces;
using Inventory.Core.Pagination;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/masters")]
public sealed class MastersController : ControllerBase
{
    private readonly IMasterService _service;

    public MastersController(IMasterService service) => _service = service;

    [HttpGet("{masterKey}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<MasterResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<MasterResponseDto>>>> Get(
        string masterKey,
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(masterKey, request, cancellationToken);
        return Ok(ApiResponse<PagedResponse<MasterResponseDto>>.Ok(result));
    }

    [HttpGet("{masterKey}/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<MasterResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MasterResponseDto>>> GetById(
        string masterKey,
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(masterKey, id, cancellationToken);
        return Ok(ApiResponse<MasterResponseDto>.Ok(result));
    }

    [HttpPost("{masterKey}")]
    [ProducesResponseType(typeof(ApiResponse<MasterResponseDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<MasterResponseDto>>> Create(
        string masterKey,
        [FromBody] MasterRequestDto request,
        CancellationToken cancellationToken)
    {
        var id = await _service.CreateAsync(masterKey, request, cancellationToken);
        var result = await _service.GetByIdAsync(masterKey, id, cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<MasterResponseDto>.Ok(result, "Master record created.", 201));
    }

    [HttpPut("{masterKey}/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<MasterResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MasterResponseDto>>> Update(
        string masterKey,
        long id,
        [FromBody] MasterRequestDto request,
        CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(masterKey, id, request, cancellationToken);
        var result = await _service.GetByIdAsync(masterKey, id, cancellationToken);
        return Ok(ApiResponse<MasterResponseDto>.Ok(result, "Master record updated."));
    }

    [HttpDelete("{masterKey}/{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string masterKey,
        long id,
        CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(masterKey, id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Master record deleted."));
    }
}
