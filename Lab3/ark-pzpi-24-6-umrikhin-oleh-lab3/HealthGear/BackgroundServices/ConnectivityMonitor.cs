using HealthGear.Application.Monitoring;
using Microsoft.Extensions.Options;

namespace HealthGear.BackgroundServices;

/// <summary>
/// Фонова служба (системний планувальник): періодично фіксує втрату зв'язку з пристроями.
/// </summary>
public class ConnectivityMonitor(
    IServiceScopeFactory scopeFactory,
    IOptions<MonitoringOptions> options,
    ILogger<ConnectivityMonitor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.ConnectivityCheckIntervalSec));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await CheckOnceAsync(stoppingToken);
        }
    }

    private async Task CheckOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            // Служба живе весь час роботи сервера, а контекст БД — лише одну перевірку.
            await using var scope = scopeFactory.CreateAsyncScope();
            var connectivity = scope.ServiceProvider.GetRequiredService<IConnectivityService>();

            var lostCount = await connectivity.DetectLostConnectionsAsync(stoppingToken);
            if (lostCount > 0)
            {
                logger.LogWarning("Connection lost with {DeviceCount} device(s)", lostCount);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Збій однієї перевірки (наприклад, тимчасова недоступність БД) не має зупиняти службу.
            logger.LogError(exception, "Connectivity check failed");
        }
    }
}
