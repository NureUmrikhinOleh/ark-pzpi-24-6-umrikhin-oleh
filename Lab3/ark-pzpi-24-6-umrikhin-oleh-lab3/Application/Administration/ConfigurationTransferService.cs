using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Settings;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Administration;

/// <summary>
/// Перенесення налаштувань і довідників між екземплярами системи.
/// Імпорт працює як «вставити або оновити» за природними ключами і не видаляє наявні записи.
/// </summary>
public class ConfigurationTransferService(
    IAppDbContext context,
    ISystemSettingsService settingsService,
    TimeProvider timeProvider) : IConfigurationTransferService
{
    public async Task<ConfigurationExportDto> ExportAsync(CancellationToken cancellationToken)
    {
        var metrics = await context.Metrics
            .AsNoTracking()
            .OrderBy(m => m.Code)
            .Select(m => new MetricExportItem(m.Code, m.Name, m.Unit))
            .ToListAsync(cancellationToken);

        var deviceTypes = await context.DeviceTypes
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new DeviceTypeExportItem(t.Name, t.Description))
            .ToListAsync(cancellationToken);

        var rules = await context.ThresholdRules
            .AsNoTracking()
            .OrderBy(r => r.DeviceType.Name)
            .ThenBy(r => r.Metric.Code)
            .Select(r => new ThresholdRuleExportItem(
                r.DeviceType.Name, r.Metric.Code, r.WarningValue, r.CriticalValue, r.DurationSec, r.Hysteresis, r.IsEnabled))
            .ToListAsync(cancellationToken);

        return new ConfigurationExportDto(
            ConfigurationExportDto.CurrentFormatVersion,
            timeProvider.GetUtcNow().UtcDateTime,
            await settingsService.GetAsync(cancellationToken),
            metrics,
            deviceTypes,
            rules);
    }

    public async Task<ImportResultDto> ImportAsync(
        ConfigurationExportDto configuration, CancellationToken cancellationToken)
    {
        if (configuration.FormatVersion != ConfigurationExportDto.CurrentFormatVersion)
        {
            throw new ValidationException(
                $"Unsupported format version {configuration.FormatVersion}. Expected {ConfigurationExportDto.CurrentFormatVersion}.");
        }

        var counter = new ImportCounter();

        await ImportMetricsAsync(configuration.Metrics, counter, cancellationToken);
        await ImportDeviceTypesAsync(configuration.DeviceTypes, counter, cancellationToken);

        // Правила посилаються на метрики й типи пристроїв, тому імпортуються після довідників.
        await context.SaveChangesAsync(cancellationToken);
        await ImportThresholdRulesAsync(configuration.ThresholdRules, counter, cancellationToken);

        await settingsService.UpdateAsync(configuration.Settings, cancellationToken);
        counter.Updated++;

        await context.SaveChangesAsync(cancellationToken);

        return new ImportResultDto(counter.Created, counter.Updated, counter.Errors);
    }

    private async Task ImportMetricsAsync(
        IReadOnlyList<MetricExportItem> items, ImportCounter counter, CancellationToken cancellationToken)
    {
        var existing = await context.Metrics.ToDictionaryAsync(m => m.Code, cancellationToken);

        foreach (var item in items)
        {
            var code = item.Code.Trim().ToUpperInvariant();
            if (existing.TryGetValue(code, out var metric))
            {
                metric.Name = item.Name.Trim();
                metric.Unit = item.Unit.Trim();
                counter.Updated++;
                continue;
            }

            context.Metrics.Add(new Metric { Code = code, Name = item.Name.Trim(), Unit = item.Unit.Trim() });
            counter.Created++;
        }
    }

    private async Task ImportDeviceTypesAsync(
        IReadOnlyList<DeviceTypeExportItem> items, ImportCounter counter, CancellationToken cancellationToken)
    {
        var existing = await context.DeviceTypes.ToDictionaryAsync(t => t.Name, cancellationToken);

        foreach (var item in items)
        {
            var name = item.Name.Trim();
            if (existing.TryGetValue(name, out var deviceType))
            {
                deviceType.Description = item.Description;
                counter.Updated++;
                continue;
            }

            context.DeviceTypes.Add(new DeviceType { Name = name, Description = item.Description });
            counter.Created++;
        }
    }

    private async Task ImportThresholdRulesAsync(
        IReadOnlyList<ThresholdRuleExportItem> items, ImportCounter counter, CancellationToken cancellationToken)
    {
        var metricIds = await context.Metrics.ToDictionaryAsync(m => m.Code, m => m.Id, cancellationToken);
        var deviceTypeIds = await context.DeviceTypes.ToDictionaryAsync(t => t.Name, t => t.Id, cancellationToken);
        var existing = await context.ThresholdRules.ToDictionaryAsync(r => (r.DeviceTypeId, r.MetricId), cancellationToken);

        foreach (var item in items)
        {
            if (!deviceTypeIds.TryGetValue(item.DeviceTypeName.Trim(), out var deviceTypeId)
                || !metricIds.TryGetValue(item.MetricCode.Trim().ToUpperInvariant(), out var metricId))
            {
                counter.Errors.Add($"Rule {item.DeviceTypeName}/{item.MetricCode}: unknown device type or metric.");
                continue;
            }

            if (item.WarningValue == item.CriticalValue)
            {
                counter.Errors.Add($"Rule {item.DeviceTypeName}/{item.MetricCode}: warning and critical values are equal.");
                continue;
            }

            if (!existing.TryGetValue((deviceTypeId, metricId), out var rule))
            {
                rule = new ThresholdRule { DeviceTypeId = deviceTypeId, MetricId = metricId };
                context.ThresholdRules.Add(rule);
                counter.Created++;
            }
            else
            {
                counter.Updated++;
            }

            rule.WarningValue = item.WarningValue;
            rule.CriticalValue = item.CriticalValue;
            rule.DurationSec = item.DurationSec;
            rule.Hysteresis = item.Hysteresis;
            rule.IsEnabled = item.IsEnabled;
        }
    }

    private sealed class ImportCounter
    {
        public int Created { get; set; }

        public int Updated { get; set; }

        public List<string> Errors { get; } = [];
    }
}
