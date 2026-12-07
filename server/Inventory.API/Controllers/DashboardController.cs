using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
public sealed class DashboardController(IErpDashboardService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<ErpDashboardDto>>> Get(
        CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(cancellationToken);
        return Ok(ApiResponse<ErpDashboardDto>.Ok(result));
    }
}
