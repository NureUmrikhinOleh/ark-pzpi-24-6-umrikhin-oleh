using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Models;
using HealthGear.Application.Common.Security;
using HealthGear.Application.Common.Time;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Monitoring;

public class DeviceEventService(IAppDbContext context, ICurrentUser currentUser) : IDeviceEventService
{
    public async Task<PagedResult<DeviceEventDto>> GetEventsAsync(
        int deviceId, DeviceEventQuery query, CancellationToken cancellationToken)
    {
        await context.Devices.EnsureVisibleAsync(deviceId, currentUser, cancellationToken);

        var events = context.DeviceEvents.AsNoTracking().Where(e => e.DeviceId == deviceId);

        if (query.EventType is not null)
        {
            events = events.Where(e => e.EventType == query.EventType);
        }

        if (query.Severity is not null)
        {
            events = events.Where(e => e.Severity == query.Severity);
        }

        if (query.OnlyActive)
        {
            events = events.Where(e => e.EndedAt == null);
        }

        if (query.From is not null)
        {
            var fromUtc = query.From.Value.AsUtc();
            events = events.Where(e => e.StartedAt >= fromUtc);
        }

        if (query.To is not null)
        {
            var toUtc = query.To.Value.AsUtc();
            events = events.Where(e => e.StartedAt < toUtc);
        }

        var totalCount = await events.CountAsync(cancellationToken);
        var items = await events
            .OrderByDescending(e => e.StartedAt)
            .ThenByDescending(e => e.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(DeviceEventDto.Projection)
            .ToListAsync(cancellationToken);

        return new PagedResult<DeviceEventDto>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<IReadOnlyList<ModeIntervalDto>> GetModeIntervalsAsync(
        int deviceId, DateTime? from, DateTime? to, CancellationToken cancellationToken)
    {
        await context.Devices.EnsureVisibleAsync(deviceId, currentUser, cancellationToken);

        var intervals = context.ModeIntervals.AsNoTracking().Where(i => i.DeviceId == deviceId);

        if (from is not null)
        {
            var fromUtc = from.Value.AsUtc();
            intervals = intervals.Where(i => i.EndedAt == null || i.EndedAt > fromUtc);
        }

        if (to is not null)
        {
            var toUtc = to.Value.AsUtc();
            intervals = intervals.Where(i => i.StartedAt < toUtc);
        }

        return await intervals
            .OrderBy(i => i.StartedAt)
            .Select(i => new ModeIntervalDto(i.Id, i.Mode, i.StartedAt, i.EndedAt))
            .ToListAsync(cancellationToken);
    }
}
