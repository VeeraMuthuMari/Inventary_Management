using Inventory.DAL.Database;
using Microsoft.Extensions.Configuration;

namespace Inventory.UnitTests;

public sealed class PostgreSqlOptionsTests
{
    [Fact]
    public void ResolveConnectionString_CombinesDevelopmentSettingsWithSecret()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Host"] = "192.168.1.127",
                ["Database:Port"] = "5433",
                ["Database:Database"] = "veera_db",
                ["Database:Username"] = "postgres",
                ["Database:Password"] = "test-secret"
            })
            .Build();

        var resolved = PostgreSqlOptions.ResolveConnectionString(configuration);

        Assert.NotNull(resolved);
        Assert.Contains("Host=192.168.1.127", resolved);
        Assert.Contains("Port=5433", resolved);
        Assert.Contains("Database=veera_db", resolved);
        Assert.Contains("Username=postgres", resolved);
        Assert.Contains("Password=test-secret", resolved);
    }

    [Fact]
    public void ResolveConnectionString_PrefersExplicitConnectionString()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:ConnectionString"] = "Host=db.internal;Database=explicit_db"
            })
            .Build();

        Assert.Equal(
            "Host=db.internal;Database=explicit_db",
            PostgreSqlOptions.ResolveConnectionString(configuration));
    }
}
