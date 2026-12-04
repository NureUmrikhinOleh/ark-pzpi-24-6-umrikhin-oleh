using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Виявляє аномальні робочі режими в нових відліках за пороговими правилами типу пристрою.
/// </summary>
/// <remarks>
/// Подія відкривається лише тоді, коли величина безперервно перебуває за порогом
/// щонайменше <see cref="ThresholdRule.DurationSec"/> секунд: поодинокий викид датчика
/// не вважається аномалією. Закривається подія з урахуванням гістерезису.
/// </remarks>
public class AnomalyDetectionService(
    IAppDbContext context,
    IServiceCaseAutomation serviceCaseAutomation,
    IOperatingModeTracker modeTracker) : IAnomalyDetectionService
{
    public async Task<AnomalyChanges> ProcessAsync(
        Device device, DateTime batchFromUtc, DateTime batchToUtc, CancellationToken cancellationToken)
    {
        var changes = new AnomalyChanges();
        var nodesWithRules = await LoadNodesWithRulesAsync(device, cancellationToken);

        foreach (var (node, rule) in nodesWithRules)
        {
            var readings = await LoadReadingsAsync(node.Id, batchFromUtc.AddSeconds(-rule.DurationSec), batchToUtc, cancellationToken);
            await ProcessNodeAsync(device, node, rule, readings, batchFromUtc, changes, cancellationToken);
        }

        await modeTracker.UpdateAsync(device.Id, batchToUtc, cancellationToken);

        return changes;
    }

    private async Task ProcessNodeAsync(
        Device device,
        MeasurementNode node,
        ThresholdRule rule,
        IReadOnlyList<Reading> readings,
        DateTime batchFromUtc,
        AnomalyChanges changes,
        CancellationToken cancellationToken)
    {
        var openEvent = await FindOpenEventAsync(device.Id, rule.Id, cancellationToken);

        // Відліки до початку відкритої події або до кінця останньої закритої вже враховано раніше.
        var watermark = openEvent?.StartedAt ?? await GetLastClosedAtAsync(device.Id, rule.Id, cancellationToken);

        DateTime? runStartedAt = null;
        var runMode = OperatingMode.Normal;

        foreach (var reading in readings.Where(r => watermark is null || r.MeasuredAt > watermark))
        {
            var mode = ThresholdEvaluator.Classify(reading.Value, rule);

            if (openEvent is not null)
            {
                // Під час відкритої події старі відліки з вікна аналізу вже оброблено попереднім пакетом.
                if (reading.MeasuredAt < batchFromUtc)
                {
                    continue;
                }

                if (ThresholdEvaluator.IsRecovered(reading.Value, rule))
                {
                    openEvent.EndedAt = reading.MeasuredAt;
                    changes.Closed.Add(openEvent);
                    openEvent = null;
                }
                else if (mode == OperatingMode.Critical && openEvent.Severity != EventSeverity.Critical)
                {
                    openEvent.Severity = EventSeverity.Critical;
                    changes.Escalated.Add(openEvent);
                    await AttachToServiceCaseAsync(device, node, openEvent, changes, cancellationToken);
                }

                continue;
            }

            if (mode == OperatingMode.Normal)
            {
                runStartedAt = null;
                runMode = OperatingMode.Normal;
                continue;
            }

            runStartedAt ??= reading.MeasuredAt;
            runMode = mode > runMode ? mode : runMode;

            if ((reading.MeasuredAt - runStartedAt.Value).TotalSeconds < rule.DurationSec)
            {
                continue;
            }

            openEvent = OpenEvent(device, rule, ThresholdEvaluator.ToSeverity(runMode), runStartedAt.Value);
            changes.Opened.Add(openEvent);
            runStartedAt = null;
            runMode = OperatingMode.Normal;

            if (openEvent.Severity == EventSeverity.Critical)
            {
                await AttachToServiceCaseAsync(device, node, openEvent, changes, cancellationToken);
            }
        }
    }

    private DeviceEvent OpenEvent(Device device, ThresholdRule rule, EventSeverity severity, DateTime startedAt)
    {
        var deviceEvent = new DeviceEvent
        {
            DeviceId = device.Id,
            RuleId = rule.Id,
            EventType = DeviceEventType.Anomaly,
            Severity = severity,
            StartedAt = startedAt
        };

        context.DeviceEvents.Add(deviceEvent);
        return deviceEvent;
    }

    private async Task AttachToServiceCaseAsync(
        Device device,
        MeasurementNode node,
        DeviceEvent deviceEvent,
        AnomalyChanges changes,
        CancellationToken cancellationToken)
    {
        var reason = $"Critical {node.Metric.Name.ToLowerInvariant()} anomaly ({node.Code})";
        var createdCase = await serviceCaseAutomation.AttachAsync(device, deviceEvent, reason, cancellationToken);

        if (createdCase is not null)
        {
            changes.CreatedServiceCases.Add(createdCase);
        }
    }

    private async Task<List<(MeasurementNode Node, ThresholdRule Rule)>> LoadNodesWithRulesAsync(
        Device device, CancellationToken cancellationToken)
    {
        var nodes = await context.MeasurementNodes
            .AsNoTracking()
            .Include(n => n.Metric)
            .Where(n => n.DeviceId == device.Id)
            .ToListAsync(cancellationToken);

        var rulesByMetric = await context.ThresholdRules
            .AsNoTracking()
            .Where(r => r.DeviceTypeId == device.DeviceTypeId && r.IsEnabled)
            .ToDictionaryAsync(r => r.MetricId, cancellationToken);

        return nodes
            .Where(n => rulesByMetric.ContainsKey(n.MetricId))
            .Select(n => (n, rulesByMetric[n.MetricId]))
            .ToList();
    }

    /// <summary>
    /// Об'єднує збережені відліки вузла з відліками поточного пакета, які ще не записано в БД.
    /// </summary>
    private async Task<IReadOnlyList<Reading>> LoadReadingsAsync(
        int nodeId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var saved = await context.Measurements
            .AsNoTracking()
            .Where(m => m.NodeId == nodeId && m.IsValid && m.MeasuredAt >= fromUtc && m.MeasuredAt <= toUtc)
            .Select(m => new Reading(m.MeasuredAt, m.Seq, m.Value))
            .ToListAsync(cancellationToken);

        var pending = context.Measurements.Local
            .Where(m => m.Id == 0 && m.NodeId == nodeId && m.IsValid)
            .Select(m => new Reading(m.MeasuredAt, m.Seq, m.Value));

        return saved
            .Concat(pending)
            .OrderBy(r => r.MeasuredAt)
            .ThenBy(r => r.Seq)
            .ToList();
    }

    private async Task<DeviceEvent?> FindOpenEventAsync(int deviceId, int ruleId, CancellationToken cancellationToken)
    {
        // Кілька вузлів однієї метрики (два датчики температури) працюють з однією подією правила.
        return context.DeviceEvents.Local.FirstOrDefault(e =>
                   e.DeviceId == deviceId && e.RuleId == ruleId && e.EventType == DeviceEventType.Anomaly && e.EndedAt is null)
               ?? await context.DeviceEvents
                   .Where(e => e.DeviceId == deviceId
                               && e.RuleId == ruleId
                               && e.EventType == DeviceEventType.Anomaly
                               && e.EndedAt == null)
                   .OrderByDescending(e => e.StartedAt)
                   .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<DateTime?> GetLastClosedAtAsync(int deviceId, int ruleId, CancellationToken cancellationToken)
    {
        return await context.DeviceEvents
            .Where(e => e.DeviceId == deviceId && e.RuleId == ruleId && e.EndedAt != null)
            .MaxAsync(e => e.EndedAt, cancellationToken);
    }

    private readonly record struct Reading(DateTime MeasuredAt, long Seq, decimal Value);
}
