using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Time;
using HealthGear.Application.Monitoring;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Telemetry;

public class TelemetryService(
    IAppDbContext context,
    IConnectivityService connectivityService,
    IAnomalyDetectionService anomalyDetectionService,
    TimeProvider timeProvider) : ITelemetryService
{
    /// <summary>
    /// Допустиме випередження годинника пристрою відносно сервера.
    /// Відліки «з майбутнього» понад цю межу свідчать про збій часу на пристрої.
    /// </summary>
    private static readonly TimeSpan MaxClockSkew = TimeSpan.FromMinutes(5);

    public async Task<TelemetryResultDto> SaveBatchAsync(
        int deviceId, TelemetryBatchRequest request, CancellationToken cancellationToken)
    {
        var device = await FindDeviceAsync(deviceId, cancellationToken);
        var nodeIdsByCode = await context.MeasurementNodes
            .Where(n => n.DeviceId == deviceId)
            .ToDictionaryAsync(n => n.Code, n => n.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var errors = new List<string>();
        var accepted = new List<Measurement>();

        // Некоректні відліки відхиляються поодинці, щоб один збійний датчик
        // не призводив до втрати всього накопиченого буфера.
        for (var index = 0; index < request.Readings.Count; index++)
        {
            var reading = request.Readings[index];
            var readingNumber = index + 1;

            if (!nodeIdsByCode.TryGetValue(reading.NodeCode.Trim(), out var nodeId))
            {
                errors.Add($"Reading #{readingNumber}: unknown node code '{reading.NodeCode}'.");
                continue;
            }

            var measuredAt = reading.MeasuredAt.AsUtc();
            if (measuredAt > now + MaxClockSkew)
            {
                errors.Add($"Reading #{readingNumber}: measurement time {measuredAt:O} is in the future.");
                continue;
            }

            accepted.Add(new Measurement
            {
                NodeId = nodeId,
                Seq = reading.Seq,
                MeasuredAt = measuredAt,
                Value = reading.Value
            });
        }

        context.Measurements.AddRange(accepted);
        await connectivityService.MarkSeenAsync(device, now, cancellationToken);

        var anomalies = accepted.Count > 0
            ? await anomalyDetectionService.ProcessAsync(
                device, accepted.Min(m => m.MeasuredAt), accepted.Max(m => m.MeasuredAt), cancellationToken)
            : new AnomalyChanges();

        // Відліки пакета, стан пристрою, виявлені аномалії й автоматичні сервісні випадки
        // зберігаються в одній транзакції.
        await context.SaveChangesAsync(cancellationToken);

        return new TelemetryResultDto(accepted.Count, errors.Count, errors, anomalies.ToResult());
    }

    public async Task RegisterHeartbeatAsync(int deviceId, CancellationToken cancellationToken)
    {
        var device = await FindDeviceAsync(deviceId, cancellationToken);

        await connectivityService.MarkSeenAsync(device, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<DeviceConfigurationDto> GetConfigurationAsync(int deviceId, CancellationToken cancellationToken)
    {
        var device = await FindDeviceAsync(deviceId, cancellationToken);

        // Правило задається для типу пристрою й метрики, а пристрій оперує кодами вузлів,
        // тому правила зіставляються з вузлами через спільну метрику.
        var thresholds = await context.MeasurementNodes
            .AsNoTracking()
            .Where(n => n.DeviceId == deviceId)
            .Join(
                context.ThresholdRules.Where(r => r.DeviceTypeId == device.DeviceTypeId && r.IsEnabled),
                node => node.MetricId,
                rule => rule.MetricId,
                (node, rule) => new { Node = node, Rule = rule })
            // Сортування — до проєкції в DTO: властивості об'єкта, створеного конструктором, EF Core не перекладає в SQL.
            .OrderBy(pair => pair.Node.Code)
            .Select(pair => new NodeThresholdDto(
                pair.Node.Code,
                pair.Node.Metric.Code,
                pair.Rule.WarningValue,
                pair.Rule.CriticalValue,
                pair.Rule.DurationSec,
                pair.Rule.Hysteresis))
            .ToListAsync(cancellationToken);

        return new DeviceConfigurationDto(device.TelemetryIntervalSec, thresholds);
    }

    private async Task<Device> FindDeviceAsync(int deviceId, CancellationToken cancellationToken)
    {
        return await context.Devices.FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken)
            ?? throw NotFoundException.For<Device>(deviceId);
    }
}
