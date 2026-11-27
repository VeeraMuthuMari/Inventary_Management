using System.ComponentModel.DataAnnotations;

namespace Inventory.API.Authentication;

public sealed class LoginRequest
{
    [Required]
    [StringLength(100)]
    public string Username { get; init; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Password { get; init; } = string.Empty;
}

public sealed class RefreshTokenRequest
{
    [Required]
    [StringLength(256)]
    public string RefreshToken { get; init; } = string.Empty;
}

public sealed class AuthSessionResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public AuthUserResponse User { get; init; } = new();
    public IReadOnlyList<AuthMenuItem> Menus { get; init; } = [];
}

public sealed class AuthUserResponse
{
    public long Id { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public IReadOnlyList<string> Permissions { get; init; } = [];
}

public sealed class AuthMenuItem
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public string? Route { get; init; }
    public string? Permission { get; init; }
    public bool Active { get; init; }
    public int Order { get; init; }
    public IReadOnlyList<AuthMenuItem> Children { get; init; } = [];
}
