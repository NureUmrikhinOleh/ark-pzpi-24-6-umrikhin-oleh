using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Time;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Telemetry;

public class TelemetryService(IAppDbContext context, TimeProvider timeProvider) : ITelemetryService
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
        var acceptedCount = 0;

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

            context.Measurements.Add(new Measurement
            {
                NodeId = nodeId,
                Seq = reading.Seq,
                MeasuredAt = measuredAt,
                Value = reading.Value
            });
            acceptedCount++;
        }

        MarkOnline(device, now);

        // Усі відліки пакета та оновлення стану пристрою зберігаються в одній транзакції.
        await context.SaveChangesAsync(cancellationToken);

        return new TelemetryResultDto(acceptedCount, errors.Count, errors);
    }

    public async Task RegisterHeartbeatAsync(int deviceId, CancellationToken cancellationToken)
    {
        var device = await FindDeviceAsync(deviceId, cancellationToken);

        MarkOnline(device, timeProvider.GetUtcNow().UtcDateTime);

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Device> FindDeviceAsync(int deviceId, CancellationToken cancellationToken)
    {
        return await context.Devices.FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken)
            ?? throw NotFoundException.For<Device>(deviceId);
    }

    private static void MarkOnline(Device device, DateTime seenAtUtc)
    {
        device.LastSeenAt = seenAtUtc;
        device.ConnectionStatus = ConnectionStatus.Online;
    }
}
