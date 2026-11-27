using Inventory.API.Extensions;
using Inventory.API.HealthChecks;
using Inventory.API.Middleware;
using Inventory.BL.Migrations;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false)
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .AddEnvironmentVariables()
        .Build())
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddOpenApi();
    builder.Services.AddInventoryFoundation(builder.Configuration);
    builder.Services.AddScoped<DatabaseHealthCheck>();
    builder.Services.AddHealthChecks()
        .AddCheck<DatabaseHealthCheck>("postgresql");

    var app = builder.Build();
    app.UseSerilogRequestLogging();
    app.UseMiddleware<GlobalExceptionMiddleware>();
    app.MapOpenApi();
    app.MapControllers();
    app.MapHealthChecks("/health");

    if (args.Any(argument => argument.Equals("migrate", StringComparison.OrdinalIgnoreCase)))
    {
        using var scope = app.Services.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<IInventoryMigrationRunner>();
        await runner.MigrateUpAsync();
        Log.Information("Migration command completed.");
        return;
    }

    var migrationOptions = app.Configuration
        .GetSection(MigrationOptions.SectionName)
        .Get<MigrationOptions>() ?? new MigrationOptions();
    if (migrationOptions.AutoMigrateOnStartup)
    {
        using var scope = app.Services.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<IInventoryMigrationRunner>();
        await runner.MigrateUpAsync();
    }

    await app.RunAsync();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Inventory API host terminated unexpectedly.");
}
finally
{
    await Log.CloseAndFlushAsync();
}
