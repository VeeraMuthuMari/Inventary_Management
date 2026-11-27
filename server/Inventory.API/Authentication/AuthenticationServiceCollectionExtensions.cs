using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace Inventory.API.Authentication;

public static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        bool enableBearerAuthentication = true,
        bool isDevelopment = false)
    {
        var signingKey = configuration[$"{AuthenticationOptions.SectionName}:JwtSigningKey"];
        if (enableBearerAuthentication && string.IsNullOrWhiteSpace(signingKey) && isDevelopment)
        {
            signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            configuration[$"{AuthenticationOptions.SectionName}:JwtSigningKey"] = signingKey;
            Console.Error.WriteLine(
                "WARNING: No Authentication:JwtSigningKey is configured. Using a temporary development key; tokens will become invalid after restart.");
        }

        var options = configuration.GetSection(AuthenticationOptions.SectionName)
            .Get<AuthenticationOptions>() ?? new AuthenticationOptions();

        services.Configure<AuthenticationOptions>(
            configuration.GetSection(AuthenticationOptions.SectionName));
        services.AddScoped<AuthService>();

        if (!enableBearerAuthentication)
            return services;

        var keyBytes = Encoding.UTF8.GetBytes(options.JwtSigningKey);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException(
                "Authentication:JwtSigningKey must contain at least 32 UTF-8 bytes. Configure it using a secret store.");
        if (options.AccessTokenMinutes <= 0 || options.RefreshTokenDays <= 0)
            throw new InvalidOperationException(
                "Authentication token lifetimes must be positive values.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwt =>
            {
                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = options.Issuer,
                    ValidateAudience = true,
                    ValidAudience = options.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtRegisteredClaimNames.Name,
                    RoleClaimType = "role"
                };
            });

        services.AddAuthorization(authorization =>
        {
            authorization.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
