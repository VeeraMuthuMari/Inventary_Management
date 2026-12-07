using Inventory.API.Authentication;
using Inventory.API.Extensions;
using Inventory.API.HealthChecks;
using Inventory.API.Middleware;
using Inventory.BL.Migrations;
using Inventory.DAL.Database;
using Inventory.DAL.Seeding;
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
    var isMigrationCommand = args.Any(argument =>
        argument.Equals("migrate", StringComparison.OrdinalIgnoreCase));
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddOpenApi();
    builder.Services.AddInventoryFoundation(builder.Configuration);
    builder.Services.AddInventoryAuthentication(
        builder.Configuration,
        !isMigrationCommand,
        builder.Environment.IsDevelopment());
    var migrationOptions = builder.Configuration
        .GetSection(MigrationOptions.SectionName)
        .Get<MigrationOptions>() ?? new MigrationOptions();
    var hasConnectionString = !string.IsNullOrWhiteSpace(
        PostgreSqlOptions.ResolveConnectionString(builder.Configuration));
    var healthChecks = builder.Services.AddHealthChecks();

    if (hasConnectionString)
    {
        builder.Services.AddScoped<DatabaseHealthCheck>();
        healthChecks.AddCheck<DatabaseHealthCheck>("postgresql");
    }

    if (migrationOptions.AutoMigrateOnStartup)
    {
        builder.Services.AddSingleton<MigrationStartupState>();
        healthChecks.AddCheck<MigrationStartupHealthCheck>("migrations");
    }

    var app = builder.Build();
    app.UseSerilogRequestLogging();
    app.UseMiddleware<GlobalExceptionMiddleware>();
    if (!isMigrationCommand)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }

    app.MapOpenApi().AllowAnonymous();
    app.MapControllers();
    if (hasConnectionString || migrationOptions.AutoMigrateOnStartup)
        app.MapHealthChecks("/health").AllowAnonymous();

    if (isMigrationCommand)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var runner = scope.ServiceProvider.GetRequiredService<IInventoryMigrationRunner>();
        await runner.MigrateUpAsync();
        await scope.ServiceProvider.GetRequiredService<AuthService>().EnsureBootstrapAdminAsync();
        await scope.ServiceProvider.GetRequiredService<IDemoDataSeeder>()
            .SeedAsync(app.Environment.IsDevelopment());
        Log.Information("Migration command completed.");
        return;
    }

    if (migrationOptions.AutoMigrateOnStartup)
    {
        var migrationState = app.Services.GetRequiredService<MigrationStartupState>();
        try
        {
            using var scope = app.Services.CreateScope();
            var runner = scope.ServiceProvider.GetRequiredService<IInventoryMigrationRunner>();
            await runner.MigrateUpAsync();
            migrationState.MarkSucceeded();
        }
        catch (Exception exception)
        {
            migrationState.MarkFailed();
            app.Logger.LogError(
                exception,
                "Automatic database migration failed. The API will continue, but /health will report unhealthy.");
        }

        if (migrationState.IsSuccessful)
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<AuthService>().EnsureBootstrapAdminAsync();
                await scope.ServiceProvider.GetRequiredService<IDemoDataSeeder>()
                    .SeedAsync(app.Environment.IsDevelopment());
            }
            catch (Exception exception)
            {
                migrationState.MarkFailed();
                app.Logger.LogError(
                    exception,
                    "Bootstrap administrator initialization failed. The API will continue, but /health will report unhealthy.");
            }
        }
    }

    await app.RunAsync();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Inventory API host terminated unexpectedly.");
    Environment.ExitCode = 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
