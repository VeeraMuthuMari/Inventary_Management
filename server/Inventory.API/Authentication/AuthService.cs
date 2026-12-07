using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Inventory.Core.Exceptions;
using Inventory.Core.Security;
using Inventory.DAL.Database;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Inventory.API.Authentication;

public sealed class AuthService(
    IDbConnectionFactory connectionFactory,
    IOptions<AuthenticationOptions> authenticationOptions,
    ILogger<AuthService> logger)
{
    private static readonly IReadOnlyList<AuthMenuItem> Menus =
    [
        new()
        {
            Id = 1,
            Title = "Masters",
            Icon = "mdi-database-cog-outline",
            Active = true,
            Order = 1,
            Children =
            [
                new() { Id = 11, Title = "Categories", Icon = "mdi-shape-outline", Route = "/masters/category", Active = true, Order = 1 },
                new() { Id = 12, Title = "Products", Icon = "mdi-package-variant", Route = "/masters/product", Active = true, Order = 2 },
                new() { Id = 13, Title = "Brands", Icon = "mdi-tag-outline", Route = "/masters/brand", Active = true, Order = 3 },
                new() { Id = 14, Title = "Units", Icon = "mdi-ruler", Route = "/masters/unit", Active = true, Order = 4 },
                new() { Id = 15, Title = "Warehouses", Icon = "mdi-warehouse", Route = "/masters/warehouse", Active = true, Order = 5 },
                new() { Id = 16, Title = "Company", Icon = "mdi-office-building-outline", Route = "/masters/company", Active = true, Order = 6 },
                new() { Id = 17, Title = "Branches", Icon = "mdi-source-branch", Route = "/masters/branch", Active = true, Order = 7 },
                new() { Id = 18, Title = "Customers", Icon = "mdi-account-outline", Route = "/masters/customer", Active = true, Order = 8 },
                new() { Id = 19, Title = "Suppliers", Icon = "mdi-account-tie-outline", Route = "/masters/supplier", Active = true, Order = 9 },
                new() { Id = 20, Title = "Taxes", Icon = "mdi-percent", Route = "/masters/tax", Active = true, Order = 10 },
                new() { Id = 21, Title = "Payment Modes", Icon = "mdi-credit-card-outline", Route = "/masters/payment-mode", Active = true, Order = 11 },
                new() { Id = 22, Title = "Expense Categories", Icon = "mdi-tag-text-outline", Route = "/masters/expense-category", Active = true, Order = 12 },
                new() { Id = 23, Title = "Roles", Icon = "mdi-shield-account-outline", Route = "/masters/role", Active = true, Order = 13 }
            ]
        },
        new()
        {
            Id = 2,
            Title = "Purchase",
            Icon = "mdi-truck-delivery-outline",
            Active = true,
            Order = 2,
            Children =
            [
                new() { Id = 21, Title = "Requisitions", Icon = "mdi-file-document-outline", Route = "/purchase/requisition", Active = true, Order = 1 },
                new() { Id = 22, Title = "Purchase Orders", Icon = "mdi-cart-outline", Route = "/purchase/order", Active = true, Order = 2 },
                new() { Id = 23, Title = "Goods Receipts", Icon = "mdi-package-down", Route = "/purchase/grn", Active = true, Order = 3 },
                new() { Id = 24, Title = "Purchase Invoices", Icon = "mdi-receipt-text-outline", Route = "/purchase/invoice", Active = true, Order = 4 }
            ]
        },
        new()
        {
            Id = 3,
            Title = "Sales",
            Icon = "mdi-point-of-sale",
            Active = true,
            Order = 3,
            Children =
            [
                new() { Id = 31, Title = "Quotations", Icon = "mdi-file-document-outline", Route = "/sales/quotation", Active = true, Order = 1 },
                new() { Id = 32, Title = "Sales Orders", Icon = "mdi-cart-outline", Route = "/sales/order", Active = true, Order = 2 },
                new() { Id = 33, Title = "Deliveries", Icon = "mdi-truck-fast-outline", Route = "/sales/delivery", Active = true, Order = 3 },
                new() { Id = 34, Title = "Sales Invoices", Icon = "mdi-receipt-text-outline", Route = "/sales/invoice", Active = true, Order = 4 },
                new() { Id = 35, Title = "POS Billing", Icon = "mdi-point-of-sale", Route = "/sales/pos", Active = true, Order = 5 }
            ]
        },
        new()
        {
            Id = 4,
            Title = "Inventory",
            Icon = "mdi-warehouse",
            Active = true,
            Order = 4,
            Children =
            [
                new() { Id = 41, Title = "Stock", Icon = "mdi-package-variant-closed", Route = "/inventory", Active = true, Order = 1 },
                new() { Id = 42, Title = "Movements", Icon = "mdi-swap-horizontal", Route = "/inventory/movements", Active = true, Order = 2 }
            ]
        },
        new()
        {
            Id = 5,
            Title = "Accounts",
            Icon = "mdi-calculator-variant-outline",
            Active = true,
            Order = 5,
            Children =
            [
                new() { Id = 51, Title = "Accounts & Finance", Icon = "mdi-cash-multiple", Route = "/accounts", Active = true, Order = 1 },
                new() { Id = 52, Title = "Outstanding", Icon = "mdi-alert-circle-outline", Route = "/accounts", Active = true, Order = 2 }
            ]
        }
    ];

    private readonly AuthenticationOptions _options = authenticationOptions.Value;

    public async Task<AuthSessionResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var username = NormalizeUsername(request.Username);
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);

        var user = await connection.QuerySingleOrDefaultAsync<UserRow>(
            new CommandDefinition(
                """
                SELECT id, username, display_name AS DisplayName,
                       password_hash AS PasswordHash, is_active AS IsActive
                FROM inventory.app_user
                WHERE username = @username;
                """,
                new { username },
                cancellationToken: cancellationToken));

        if (user is null || !user.IsActive || !PasswordHelper.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid username or password.");

        return await CreateSessionAsync(connection, user, Guid.NewGuid(), null, cancellationToken);
    }

    public async Task<AuthSessionResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = HashRefreshToken(request.RefreshToken);
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var refresh = await connection.QuerySingleOrDefaultAsync<RefreshTokenRow>(
            new CommandDefinition(
                """
                SELECT rt.id, rt.user_id AS UserId, rt.session_id AS SessionId,
                       rt.expires_at AS ExpiresAt, rt.revoked_at AS RevokedAt,
                       u.username, u.display_name AS DisplayName,
                       u.is_active AS IsActive
                FROM inventory.refresh_token rt
                JOIN inventory.app_user u ON u.id = rt.user_id
                WHERE rt.token_hash = @tokenHash
                FOR UPDATE OF rt;
                """,
                new { tokenHash },
                transaction,
                cancellationToken: cancellationToken));

        if (refresh is null ||
            refresh.RevokedAt.HasValue ||
            refresh.ExpiresAt <= DateTimeOffset.UtcNow ||
            !refresh.IsActive)
        {
            throw new UnauthorizedException("Refresh token is invalid or expired.");
        }

        await connection.ExecuteAsync(
            new CommandDefinition(
                "UPDATE inventory.refresh_token SET revoked_at = @now WHERE id = @id;",
                new { now = DateTimeOffset.UtcNow, refresh.Id },
                transaction,
                cancellationToken: cancellationToken));

        var user = new UserRow
        {
            Id = refresh.UserId,
            Username = refresh.Username,
            DisplayName = refresh.DisplayName,
            IsActive = refresh.IsActive
        };
        var session = await CreateSessionAsync(
            connection,
            user,
            refresh.SessionId,
            transaction,
            cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return session;
    }

    public async Task RevokeSessionAsync(
        long userId,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE inventory.refresh_token
                SET revoked_at = @now
                WHERE user_id = @userId
                  AND session_id = @sessionId
                  AND revoked_at IS NULL;
                """,
                new { now = DateTimeOffset.UtcNow, userId, sessionId },
                cancellationToken: cancellationToken));
    }

    public IReadOnlyList<AuthMenuItem> GetMenus() => Menus;

    public async Task EnsureBootstrapAdminAsync(CancellationToken cancellationToken = default)
    {
        var username = _options.BootstrapAdmin.Username?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = _options.BootstrapAdmin.Password;

        if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "No bootstrap admin is configured. Set Authentication:BootstrapAdmin:Username and Password to create the first login.");
            return;
        }

        var displayName = string.IsNullOrWhiteSpace(_options.BootstrapAdmin.DisplayName)
            ? "Administrator"
            : _options.BootstrapAdmin.DisplayName.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Configure both Authentication:BootstrapAdmin:Username and Authentication:BootstrapAdmin:Password.");
        if (username.Length > 100)
            throw new InvalidOperationException("The bootstrap admin username cannot exceed 100 characters.");
        if (displayName.Length > 255)
            throw new InvalidOperationException("The bootstrap admin display name cannot exceed 255 characters.");
        if (password.Length < 12)
            throw new InvalidOperationException("The bootstrap admin password must contain at least 12 characters.");

        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var inserted = await connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO inventory.app_user (username, display_name, password_hash)
                VALUES (@username, @displayName, @passwordHash)
                ON CONFLICT (username) DO NOTHING;
                """,
                new
                {
                    username,
                    displayName,
                    passwordHash = PasswordHelper.Hash(password)
                },
                cancellationToken: cancellationToken));

        if (inserted > 0)
            logger.LogInformation("The bootstrap administrator account was created.");
        else
            logger.LogDebug("The configured bootstrap administrator already exists; its password was not changed.");
    }

    private async Task<AuthSessionResponse> CreateSessionAsync(
        System.Data.Common.DbConnection connection,
        UserRow user,
        Guid sessionId,
        System.Data.Common.DbTransaction? transaction,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var refreshToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));
        var refreshExpiresAt = now.AddDays(_options.RefreshTokenDays);
        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO inventory.refresh_token (user_id, session_id, token_hash, expires_at)
                VALUES (@userId, @sessionId, @tokenHash, @expiresAt);
                """,
                new
                {
                    userId = user.Id,
                    sessionId,
                    tokenHash = HashRefreshToken(refreshToken),
                    expiresAt = refreshExpiresAt
                },
                transaction,
                cancellationToken: cancellationToken));

        var accessToken = CreateAccessToken(user, sessionId, now);
        return new AuthSessionResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = new AuthUserResponse
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Username = user.Username,
                Permissions = ["admin"]
            },
            Menus = Menus
        };
    }

    private string CreateAccessToken(UserRow user, Guid sessionId, DateTimeOffset issuedAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.JwtSigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
            new Claim("role", "Administrator"),
            new Claim("sid", sessionId.ToString("D")),
            new Claim("permission", "admin")
        };
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            issuedAt.UtcDateTime,
            issuedAt.AddMinutes(_options.AccessTokenMinutes).UtcDateTime,
            credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string NormalizeUsername(string username) =>
        username.Trim().ToLowerInvariant();

    private static string HashRefreshToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private sealed class UserRow
    {
        public long Id { get; init; }
        public string Username { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public string PasswordHash { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }

    private sealed class RefreshTokenRow
    {
        public long Id { get; init; }
        public long UserId { get; init; }
        public Guid SessionId { get; init; }
        public DateTimeOffset ExpiresAt { get; init; }
        public DateTimeOffset? RevokedAt { get; init; }
        public string Username { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
