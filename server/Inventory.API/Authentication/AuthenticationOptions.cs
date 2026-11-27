namespace Inventory.API.Authentication;

public sealed class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public string JwtSigningKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "InventoryManagement";
    public string Audience { get; set; } = "InventoryManagementClient";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
    public BootstrapAdminOptions BootstrapAdmin { get; set; } = new();
}

public sealed class BootstrapAdminOptions
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "Administrator";
}
