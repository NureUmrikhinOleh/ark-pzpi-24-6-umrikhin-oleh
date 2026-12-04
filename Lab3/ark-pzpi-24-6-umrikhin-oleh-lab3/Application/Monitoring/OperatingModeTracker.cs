using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Monitoring;

public class OperatingModeTracker(IAppDbContext context) : IOperatingModeTracker
{
    public async Task UpdateAsync(int deviceId, DateTime atUtc, CancellationToken cancellationToken)
    {
        var mode = await GetCurrentModeAsync(deviceId, cancellationToken);

        var currentInterval = context.ModeIntervals.Local
            .FirstOrDefault(i => i.DeviceId == deviceId && i.EndedAt is null)
            ?? await context.ModeIntervals
                .Where(i => i.DeviceId == deviceId && i.EndedAt == null)
                .OrderByDescending(i => i.StartedAt)
                .FirstOrDefaultAsync(cancellationToken);

        if (currentInterval?.Mode == mode)
        {
            return;
        }

        if (currentInterval is not null)
        {
            // Відліки з буфера пристрою можуть прийти із запізненням: інтервал не закінчується раніше, ніж почався.
            currentInterval.EndedAt = atUtc < currentInterval.StartedAt ? currentInterval.StartedAt : atUtc;
        }

        context.ModeIntervals.Add(new ModeInterval
        {
            DeviceId = deviceId,
            Mode = mode,
            StartedAt = currentInterval?.EndedAt ?? atUtc
        });
    }

    /// <summary>
    /// Режим пристрою визначається найсерйознішою з його незавершених аномалій.
    /// </summary>
    private async Task<OperatingMode> GetCurrentModeAsync(int deviceId, CancellationToken cancellationToken)
    {
        var savedSeverities = await context.DeviceEvents
            .Where(e => e.DeviceId == deviceId && e.EventType == DeviceEventType.Anomaly && e.EndedAt == null)
            .Select(e => new { e.Id, e.Severity })
            .ToListAsync(cancellationToken);

        // Локальні зміни (ще не збережені) мають пріоритет над станом у БД.
        var localEvents = context.DeviceEvents.Local
            .Where(e => e.DeviceId == deviceId && e.EventType == DeviceEventType.Anomaly)
            .ToList();
        var localIds = localEvents.Select(e => e.Id).Where(id => id != 0).ToHashSet();

        var severities = savedSeverities
            .Where(e => !localIds.Contains(e.Id))
            .Select(e => e.Severity)
            .Concat(localEvents.Where(e => e.EndedAt is null).Select(e => e.Severity))
            .ToList();

        return severities.Count == 0
            ? OperatingMode.Normal
            : ThresholdEvaluator.ToMode(severities.Max());
    }
}
