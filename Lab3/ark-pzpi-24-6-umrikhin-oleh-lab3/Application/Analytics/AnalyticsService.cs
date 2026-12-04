using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Localization;
using HealthGear.Application.Common.Security;
using HealthGear.Application.Common.Time;
using HealthGear.Application.Monitoring;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Analytics;

public class AnalyticsService(IAppDbContext context, ICurrentUser currentUser, TimeProvider timeProvider)
    : IAnalyticsService
{
    private static readonly TimeSpan DefaultPeriod = TimeSpan.FromDays(1);

    public async Task<DeviceStatisticsDto> GetDeviceStatisticsAsync(
        int deviceId, StatisticsQuery query, CancellationToken cancellationToken)
    {
        var device = await context.Devices
            .AsNoTracking()
            .VisibleTo(currentUser)
            .FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken)
            ?? throw NotFoundException.For<Device>(deviceId);

        var toUtc = query.To?.AsUtc() ?? timeProvider.GetUtcNow().UtcDateTime;
        var fromUtc = query.From?.AsUtc() ?? toUtc - DefaultPeriod;
        if (fromUtc >= toUtc)
        {
            throw new ValidationException("Parameter 'from' must be earlier than 'to'.");
        }

        var nodes = await LoadNodesAsync(deviceId, cancellationToken);
        var nodeStatistics = new List<NodeStatisticsDto>();
        foreach (var node in nodes)
        {
            nodeStatistics.Add(await GetNodeStatisticsAsync(device, node, fromUtc, toUtc, cancellationToken));
        }

        var events = await context.DeviceEvents
            .AsNoTracking()
            .Where(e => e.DeviceId == deviceId && e.StartedAt >= fromUtc && e.StartedAt < toUtc)
            .GroupBy(e => e.EventType)
            .Select(g => new { EventType = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return new DeviceStatisticsDto(
            device.Id,
            device.SerialNumber,
            fromUtc,
            toUtc,
            UserTime.ToLocal(fromUtc, currentUser.TimeZone),
            UserTime.ToLocal(toUtc, currentUser.TimeZone),
            currentUser.TimeZone,
            currentUser.UnitSystem,
            nodeStatistics,
            await GetModeSharesAsync(deviceId, fromUtc, toUtc, cancellationToken),
            events.Where(e => e.EventType == DeviceEventType.Anomaly).Sum(e => e.Count),
            events.Where(e => e.EventType == DeviceEventType.ConnectionLost).Sum(e => e.Count));
    }

    public async Task<RepairComparisonDto> CompareRepairAsync(
        int serviceCaseId, int windowHours, CancellationToken cancellationToken)
    {
        if (windowHours is < 1 or > 24 * 30)
        {
            throw new ValidationException("Parameter 'windowHours' must be between 1 and 720.");
        }

        var serviceCase = await context.ServiceCases
            .AsNoTracking()
            .Include(c => c.Device)
            .FirstOrDefaultAsync(c => c.Id == serviceCaseId, cancellationToken)
            ?? throw NotFoundException.For<ServiceCase>(serviceCaseId);

        var repairedAt = serviceCase.ResolvedAt ?? serviceCase.ClosedAt
            ?? throw new ConflictException("The service case is not resolved yet, so there is no 'after' period.");

        var window = TimeSpan.FromHours(windowHours);
        var beforeFrom = serviceCase.OpenedAt - window;
        var afterTo = repairedAt + window;

        var rulesByMetric = await context.ThresholdRules
            .AsNoTracking()
            .Where(r => r.DeviceTypeId == serviceCase.Device.DeviceTypeId)
            .ToDictionaryAsync(r => r.MetricId, cancellationToken);

        var comparisons = new List<MetricComparisonDto>();
        foreach (var node in await LoadNodesAsync(serviceCase.DeviceId, cancellationToken))
        {
            var before = StatisticsCalculator.Describe(
                await LoadValuesAsync(node.Id, beforeFrom, serviceCase.OpenedAt, cancellationToken));
            var after = StatisticsCalculator.Describe(
                await LoadValuesAsync(node.Id, repairedAt, afterTo, cancellationToken));

            comparisons.Add(Compare(node, rulesByMetric.GetValueOrDefault(node.MetricId), before, after));
        }

        return new RepairComparisonDto(
            serviceCase.Id,
            serviceCase.DeviceId,
            beforeFrom,
            serviceCase.OpenedAt,
            repairedAt,
            afterTo,
            currentUser.UnitSystem,
            comparisons);
    }

    private MetricComparisonDto Compare(
        MeasurementNode node, ThresholdRule? rule, DescriptiveStatistics? before, DescriptiveStatistics? after)
    {
        var unit = node.Metric.Unit;
        var displayUnit = UnitConverter.GetDisplayUnit(unit, currentUser.UnitSystem);

        if (before is null || after is null)
        {
            return new MetricComparisonDto(
                node.Code, node.Metric.Code, displayUnit, ConvertStatistics(before, unit), ConvertStatistics(after, unit),
                null, null, null, false, RepairAssessment.InsufficientData);
        }

        var meanChange = after.Mean - before.Mean;
        var welchT = StatisticsCalculator.WelchT(before, after);
        var isSignificant = welchT is null
            ? meanChange != 0
            : Math.Abs(welchT.Value) >= StatisticsCalculator.SignificanceThreshold;

        return new MetricComparisonDto(
            node.Code,
            node.Metric.Code,
            displayUnit,
            ConvertStatistics(before, unit),
            ConvertStatistics(after, unit),
            UnitConverter.ConvertDifference(meanChange, unit, currentUser.UnitSystem),
            StatisticsCalculator.PercentChange(before.Mean, after.Mean),
            welchT,
            isSignificant,
            Assess(meanChange, isSignificant, rule));
    }

    /// <summary>
    /// Напрямок покращення визначає порогове правило: для «верхньої» межі (температура)
    /// покращенням є зменшення середнього, для «нижньої» (напруга, оберти) — збільшення.
    /// </summary>
    private static RepairAssessment Assess(double meanChange, bool isSignificant, ThresholdRule? rule)
    {
        if (!isSignificant)
        {
            return RepairAssessment.NoSignificantChange;
        }

        if (rule is null)
        {
            return RepairAssessment.InsufficientData;
        }

        var isImprovement = ThresholdEvaluator.IsUpperBound(rule) ? meanChange < 0 : meanChange > 0;
        return isImprovement ? RepairAssessment.Improved : RepairAssessment.Worsened;
    }

    private async Task<NodeStatisticsDto> GetNodeStatisticsAsync(
        Device device, MeasurementNode node, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var readings = await context.Measurements
            .AsNoTracking()
            .Where(m => m.NodeId == node.Id && m.IsValid && m.MeasuredAt >= fromUtc && m.MeasuredAt < toUtc)
            .OrderBy(m => m.Seq)
            .Select(m => new { m.Seq, m.Value })
            .ToListAsync(cancellationToken);

        var statistics = StatisticsCalculator.Describe(readings.Select(r => (double)r.Value).ToList());
        var expectedCount = device.TelemetryIntervalSec > 0
            ? (int)Math.Floor((toUtc - fromUtc).TotalSeconds / device.TelemetryIntervalSec)
            : 0;
        var completeness = expectedCount == 0 ? 100 : Math.Min(100, readings.Count * 100.0 / expectedCount);

        return new NodeStatisticsDto(
            node.Code,
            node.Metric.Code,
            node.Metric.Name,
            UnitConverter.GetDisplayUnit(node.Metric.Unit, currentUser.UnitSystem),
            ConvertStatistics(statistics, node.Metric.Unit),
            readings.Count,
            expectedCount,
            Math.Round(completeness, 2),
            CountSequenceGaps(readings.Select(r => r.Seq).ToList()));
    }

    /// <summary>
    /// Кількість відліків, яких бракує між сусідніми порядковими номерами (наприклад, 5 → 8 дає 2).
    /// </summary>
    public static long CountSequenceGaps(IReadOnlyList<long> sortedSeqs)
    {
        long missing = 0;
        for (var i = 1; i < sortedSeqs.Count; i++)
        {
            var gap = sortedSeqs[i] - sortedSeqs[i - 1] - 1;
            if (gap > 0)
            {
                missing += gap;
            }
        }

        return missing;
    }

    /// <summary>
    /// Частка періоду в кожному робочому режимі: інтервали режимів обрізаються межами періоду.
    /// </summary>
    private async Task<IReadOnlyList<ModeShareDto>> GetModeSharesAsync(
        int deviceId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var intervals = await context.ModeIntervals
            .AsNoTracking()
            .Where(i => i.DeviceId == deviceId && i.StartedAt < toUtc && (i.EndedAt == null || i.EndedAt > fromUtc))
            .ToListAsync(cancellationToken);

        var periodHours = (toUtc - fromUtc).TotalHours;

        return intervals
            .GroupBy(i => i.Mode)
            .Select(g =>
            {
                var hours = g.Sum(i => (Min(i.EndedAt ?? toUtc, toUtc) - Max(i.StartedAt, fromUtc)).TotalHours);
                return new ModeShareDto(g.Key, Math.Round(hours, 3), Math.Round(hours / periodHours * 100, 2));
            })
            .OrderBy(s => s.Mode)
            .ToList();
    }

    private DescriptiveStatistics? ConvertStatistics(DescriptiveStatistics? statistics, string unit)
    {
        if (statistics is null)
        {
            return null;
        }

        var units = currentUser.UnitSystem;
        return statistics with
        {
            Min = UnitConverter.ConvertValue(statistics.Min, unit, units),
            Max = UnitConverter.ConvertValue(statistics.Max, unit, units),
            Mean = UnitConverter.ConvertValue(statistics.Mean, unit, units),
            StandardDeviation = UnitConverter.ConvertDifference(statistics.StandardDeviation, unit, units),
            Median = UnitConverter.ConvertValue(statistics.Median, unit, units),
            Percentile95 = UnitConverter.ConvertValue(statistics.Percentile95, unit, units)
        };
    }

    private async Task<List<MeasurementNode>> LoadNodesAsync(int deviceId, CancellationToken cancellationToken)
    {
        return await context.MeasurementNodes
            .AsNoTracking()
            .Include(n => n.Metric)
            .Where(n => n.DeviceId == deviceId)
            .OrderBy(n => n.Code)
            .ToListAsync(cancellationToken);
    }

    private async Task<List<double>> LoadValuesAsync(
        int nodeId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var values = await context.Measurements
            .AsNoTracking()
            .Where(m => m.NodeId == nodeId && m.IsValid && m.MeasuredAt >= fromUtc && m.MeasuredAt < toUtc)
            .Select(m => m.Value)
            .ToListAsync(cancellationToken);

        return values.Select(v => (double)v).ToList();
    }

    private static DateTime Min(DateTime first, DateTime second)
    {
        return first < second ? first : second;
    }

    private static DateTime Max(DateTime first, DateTime second)
    {
        return first > second ? first : second;
    }
}
