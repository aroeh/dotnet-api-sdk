using Dotnet.API.SDK.Health;

namespace Demo.API;

public class StartupBackgroundService
(
    ILogger<StartupBackgroundService> logger,
    StartupHealthCheck healthCheck
) : BackgroundService
{
    private readonly StartupHealthCheck _healthCheck = healthCheck;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Simulate the effect of a long-running task.
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        _healthCheck.StartupCompleted = true;
        logger.LogInformation("Startup completed.");
        await StopAsync(stoppingToken);
    }

    public override async Task StopAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Startup Background Service is stopping.");
        await base.StopAsync(stoppingToken);
    }
}