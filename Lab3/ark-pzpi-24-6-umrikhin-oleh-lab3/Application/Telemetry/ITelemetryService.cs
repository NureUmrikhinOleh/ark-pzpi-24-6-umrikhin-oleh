namespace HealthGear.Application.Telemetry;

/// <summary>
/// Прийом даних від IoT-пристроїв.
/// </summary>
public interface ITelemetryService
{
    Task<TelemetryResultDto> SaveBatchAsync(
        int deviceId, TelemetryBatchRequest request, CancellationToken cancellationToken);

    Task RegisterHeartbeatAsync(int deviceId, CancellationToken cancellationToken);
}
