using Inventory.API.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Inventory.API.Tests;

public sealed class MigrationStartupHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_ReportsMigrationFailureUntilSuccessfulRun()
    {
        var state = new MigrationStartupState();
        var healthCheck = new MigrationStartupHealthCheck(state);
        var context = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration(
                "migrations",
                _ => healthCheck,
                HealthStatus.Unhealthy,
                [])
        };

        state.MarkFailed();
        var failedResult = await healthCheck.CheckHealthAsync(context);

        Assert.Equal(HealthStatus.Unhealthy, failedResult.Status);

        state.MarkSucceeded();
        var successfulResult = await healthCheck.CheckHealthAsync(context);

        Assert.Equal(HealthStatus.Healthy, successfulResult.Status);
    }
}
