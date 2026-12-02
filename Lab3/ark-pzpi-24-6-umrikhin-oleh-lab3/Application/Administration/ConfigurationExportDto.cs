using HealthGear.Application.Settings;

namespace HealthGear.Application.Administration;

/// <summary>
/// Налаштування системи та довідники у форматі для перенесення між серверами.
/// Записи пов'язуються за природними ключами (код метрики, назва типу пристрою), а не за ідентифікаторами.
/// </summary>
/// <param name="FormatVersion">Версія формату файлу.</param>
/// <param name="ExportedAt">Момент експорту (UTC).</param>
/// <param name="Settings">Налаштування бізнес-логіки.</param>
/// <param name="Metrics">Довідник метрик.</param>
/// <param name="DeviceTypes">Довідник типів пристроїв.</param>
/// <param name="ThresholdRules">Порогові правила.</param>
public record ConfigurationExportDto(
    int FormatVersion,
    DateTime ExportedAt,
    SystemSettingsDto Settings,
    IReadOnlyList<MetricExportItem> Metrics,
    IReadOnlyList<DeviceTypeExportItem> DeviceTypes,
    IReadOnlyList<ThresholdRuleExportItem> ThresholdRules)
{
    public const int CurrentFormatVersion = 1;
}
