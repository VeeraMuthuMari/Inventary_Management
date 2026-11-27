using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Inventory.DAL.Database;

namespace Inventory.BL.Migrations;

public interface IInventoryMigrationRunner
{
    Task MigrateUpAsync(CancellationToken cancellationToken = default);
}

public sealed class InventoryMigrationRunner(
    IServiceProvider serviceProvider,
    IConfiguration connectionConfiguration,
    IOptions<MigrationOptions> migrationOptions,
    IHostEnvironment environment,
    ILogger<InventoryMigrationRunner> logger) : IInventoryMigrationRunner
{
    public Task MigrateUpAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (environment.IsProduction() && !migrationOptions.Value.AllowProductionMigrations)
            throw new InvalidOperationException(
                "Production migrations are disabled. Set Migration:AllowProductionMigrations=true explicitly before running.");

        var connectionString = PostgreSqlOptions.ResolveConnectionString(connectionConfiguration);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database:ConnectionString is not configured.");

        using var scope = serviceProvider.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
        runner.MigrateUp();

        logger.LogInformation(
            "Inventory migrations completed successfully for {Environment}.",
            environment.EnvironmentName);
        return Task.CompletedTask;
    }
}

public sealed class UnconfiguredInventoryMigrationRunner : IInventoryMigrationRunner
{
    public Task MigrateUpAsync(CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException(
            "Database:ConnectionString is not configured. Set it through appsettings or environment variables.");
}
