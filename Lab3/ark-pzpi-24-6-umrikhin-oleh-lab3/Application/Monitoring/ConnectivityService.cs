using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Settings;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Monitoring;

public class ConnectivityService(
    IAppDbContext context,
    ISystemSettingsService settingsService,
    TimeProvider timeProvider) : IConnectivityService
{
    public async Task MarkSeenAsync(Device device, DateTime seenAtUtc, CancellationToken cancellationToken)
    {
        if (device.ConnectionStatus == ConnectionStatus.Offline)
        {
            await RegisterRestoredConnectionAsync(device, seenAtUtc, cancellationToken);
        }

        device.ConnectionStatus = ConnectionStatus.Online;
        device.LastSeenAt = seenAtUtc;
    }

    public async Task<int> DetectLostConnectionsAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetEntityAsync(cancellationToken);
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var onlineDevices = await context.Devices
            .Where(d => d.IsActive && d.ConnectionStatus == ConnectionStatus.Online && d.LastSeenAt != null)
            .ToListAsync(cancellationToken);

        var lostDevices = onlineDevices
            .Where(d => IsSilentTooLong(d, settings.OfflineAfterMissedIntervals, nowUtc))
            .ToList();

        foreach (var device in lostDevices)
        {
            device.ConnectionStatus = ConnectionStatus.Offline;
            context.DeviceEvents.Add(new DeviceEvent
            {
                DeviceId = device.Id,
                EventType = DeviceEventType.ConnectionLost,
                Severity = EventSeverity.Warning,
                // Зв'язок втрачено одразу після останнього сигналу, а не в момент перевірки.
                StartedAt = device.LastSeenAt!.Value
            });
        }

        if (lostDevices.Count > 0)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        return lostDevices.Count;
    }

    /// <summary>
    /// Пристрій вважається недоступним, якщо від останнього сигналу минуло більше,
    /// ніж <paramref name="missedIntervals"/> очікуваних інтервалів телеметрії.
    /// </summary>
    public static bool IsSilentTooLong(Device device, int missedIntervals, DateTime nowUtc)
    {
        if (device.LastSeenAt is null || device.TelemetryIntervalSec <= 0)
        {
            return false;
        }

        var allowedSilence = TimeSpan.FromSeconds((double)device.TelemetryIntervalSec * missedIntervals);
        return nowUtc - device.LastSeenAt.Value > allowedSilence;
    }

    private async Task RegisterRestoredConnectionAsync(Device device, DateTime seenAtUtc, CancellationToken cancellationToken)
    {
        var lostEvent = await context.DeviceEvents
            .Where(e => e.DeviceId == device.Id && e.EventType == DeviceEventType.ConnectionLost && e.EndedAt == null)
            .OrderByDescending(e => e.StartedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (lostEvent is not null)
        {
            lostEvent.EndedAt = seenAtUtc;
        }

        context.DeviceEvents.Add(new DeviceEvent
        {
            DeviceId = device.Id,
            EventType = DeviceEventType.ConnectionRestored,
            Severity = EventSeverity.Info,
            StartedAt = seenAtUtc,
            EndedAt = seenAtUtc
        });
    }
}
