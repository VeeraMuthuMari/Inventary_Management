using Inventory.API.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Inventory.API.Tests;

public sealed class AuthenticationConfigurationTests
{
    [Fact]
    public void AddInventoryAuthentication_RequiresAuthenticationByDefault()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:JwtSigningKey"] = "0123456789abcdef0123456789abcdef"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddInventoryAuthentication(configuration);

        using var provider = services.BuildServiceProvider();
        var fallbackPolicy = provider.GetRequiredService<IOptions<AuthorizationOptions>>()
            .Value.FallbackPolicy;

        Assert.NotNull(fallbackPolicy);
        Assert.Contains(
            fallbackPolicy.Requirements,
            requirement => requirement is DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    public void AddInventoryAuthentication_RejectsShortSigningKey()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:JwtSigningKey"] = "too-short"
            })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(
            () => new ServiceCollection().AddInventoryAuthentication(configuration));

        Assert.Contains("at least 32 UTF-8 bytes", exception.Message);
    }

    [Fact]
    public void AddInventoryAuthentication_GeneratesTemporaryKeyWhenDevelopmentKeyIsMissing()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddInventoryAuthentication(configuration, isDevelopment: true);

        Assert.True(
            System.Text.Encoding.UTF8.GetByteCount(
                configuration["Authentication:JwtSigningKey"] ?? string.Empty) >= 32);
    }

    [Fact]
    public void AddInventoryAuthentication_StillRequiresKeyOutsideDevelopment()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();

        var exception = Assert.Throws<InvalidOperationException>(
            () => new ServiceCollection().AddInventoryAuthentication(configuration, isDevelopment: false));

        Assert.Contains("at least 32 UTF-8 bytes", exception.Message);
    }
}
