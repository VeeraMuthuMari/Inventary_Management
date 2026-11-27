using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Inventory.DAL.Database;

namespace Inventory.BL.Migrations;

public static class MigrationServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryMigrations(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = PostgreSqlOptions.ResolveConnectionString(configuration);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddScoped<IInventoryMigrationRunner, UnconfiguredInventoryMigrationRunner>();
            services.AddOptions<MigrationOptions>()
                .Bind(configuration.GetSection(MigrationOptions.SectionName));
            return services;
        }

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
