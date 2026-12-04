using HealthGear.Application.Common.Models;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Журнал подій пристрою (аномалії, втрата й відновлення зв'язку) та історія робочих режимів.
/// </summary>
public interface IDeviceEventService
{
    Task<PagedResult<DeviceEventDto>> GetEventsAsync(
        int deviceId, DeviceEventQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<ModeIntervalDto>> GetModeIntervalsAsync(
        int deviceId, DateTime? from, DateTime? to, CancellationToken cancellationToken);
}
