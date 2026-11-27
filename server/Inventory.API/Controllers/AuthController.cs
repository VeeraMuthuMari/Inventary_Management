using System.Globalization;
using Inventory.API.Authentication;
using Inventory.Core.Exceptions;
using Inventory.Core.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthSessionResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var session = await authService.LoginAsync(request, cancellationToken);
        return Ok(ApiResponse<AuthSessionResponse>.Ok(session, "Signed in successfully."));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthSessionResponse>>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var session = await authService.RefreshAsync(request, cancellationToken);
        return Ok(ApiResponse<AuthSessionResponse>.Ok(session, "Access token refreshed."));
    }

    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout(CancellationToken cancellationToken)
    {
        if (!long.TryParse(
                User.FindFirst("sub")?.Value,
                CultureInfo.InvariantCulture,
                out var userId) ||
            !Guid.TryParse(User.FindFirst("sid")?.Value, out var sessionId))
        {
            throw new UnauthorizedException("The access token is invalid.");
        }

        await authService.RevokeSessionAsync(userId, sessionId, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Signed out successfully."));
    }

    [HttpGet("menus")]
    public ActionResult<ApiResponse<IReadOnlyList<AuthMenuItem>>> GetMenus() =>
        Ok(ApiResponse<IReadOnlyList<AuthMenuItem>>.Ok(authService.GetMenus()));
}
