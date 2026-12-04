using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Models;
using HealthGear.Application.Common.Security;
using HealthGear.Application.Common.Time;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Measurements;

public class MeasurementService(IAppDbContext context, ICurrentUser currentUser, TimeProvider timeProvider)
    : IMeasurementService
{
    private static readonly TimeSpan DefaultPeriod = TimeSpan.FromDays(1);

    public async Task<PagedResult<MeasurementDto>> GetSeriesAsync(
        int deviceId, MeasurementQuery query, CancellationToken cancellationToken)
    {
        await context.Devices.EnsureVisibleAsync(deviceId, currentUser, cancellationToken);

        var (fromUtc, toUtc) = ResolvePeriod(query);

        var measurements = context.Measurements
            .AsNoTracking()
            .Where(m => m.Node.DeviceId == deviceId
                        && m.MeasuredAt >= fromUtc
                        && m.MeasuredAt < toUtc);

        if (!string.IsNullOrWhiteSpace(query.Metric))
        {
            var metricCode = query.Metric.Trim().ToUpperInvariant();
            measurements = measurements.Where(m => m.Node.Metric.Code == metricCode);
        }

        if (!string.IsNullOrWhiteSpace(query.NodeCode))
        {
            var nodeCode = query.NodeCode.Trim().ToUpperInvariant();
            measurements = measurements.Where(m => m.Node.Code == nodeCode);
        }

        var totalCount = await measurements.CountAsync(cancellationToken);
        var items = await measurements
            .OrderBy(m => m.MeasuredAt)
            .ThenBy(m => m.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MeasurementDto.Projection)
            .ToListAsync(cancellationToken);

        var converted = items
            .Select(item => MeasurementDto.ForUser(item, currentUser.UnitSystem, currentUser.TimeZone))
            .ToList();

        return new PagedResult<MeasurementDto>(converted, totalCount, query.Page, query.PageSize);
    }

    private (DateTime FromUtc, DateTime ToUtc) ResolvePeriod(MeasurementQuery query)
    {
        var toUtc = query.To?.AsUtc() ?? timeProvider.GetUtcNow().UtcDateTime;
        var fromUtc = query.From?.AsUtc() ?? toUtc - DefaultPeriod;

        if (fromUtc >= toUtc)
        {
            throw new ValidationException("Parameter 'from' must be earlier than 'to'.");
        }

        return (fromUtc, toUtc);
    }
}
