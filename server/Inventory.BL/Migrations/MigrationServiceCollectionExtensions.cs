using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Inventory.BL.Migrations;

public static class MigrationServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryMigrations(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["Database:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database:ConnectionString is not configured.");

        services.AddOptions<MigrationOptions>()
            .Bind(configuration.GetSection(MigrationOptions.SectionName));

        services
            .AddFluentMigratorCore()
            .ConfigureRunner(builder => builder
                .AddPostgres()
                    .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Initial.InitialInventorySchemaMigration).Assembly).For.Migrations())
            .AddLogging(builder => builder.AddFluentMigratorConsole());

        services.AddScoped<IInventoryMigrationRunner, InventoryMigrationRunner>();
        return services;
    }
}
