using System.Data.Common;
using Inventory.DAL.Database;
using Inventory.DAL.Seeding;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Inventory.UnitTests;

public sealed class DemoDataSeederTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task SeedAsync_DoesNotOpenDatabaseWhenDisabledOrNotDevelopment(
        bool isDevelopment,
        bool enabled)
    {
        var seeder = new DemoDataSeeder(
            new UnexpectedConnectionFactory(),
            Options.Create(new DemoDataOptions { Enabled = enabled }),
            NullLogger<DemoDataSeeder>.Instance);

        await seeder.SeedAsync(isDevelopment);
    }

    private sealed class UnexpectedConnectionFactory : IDbConnectionFactory
    {
        public DbConnection CreateConnection() =>
            throw new InvalidOperationException("The demo seeder must not open the database.");

        public Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("The demo seeder must not open the database.");
    }
}
