namespace HealthGear.Application.Administration;

public record ThresholdRuleExportItem(
    string DeviceTypeName,
    string MetricCode,
    decimal WarningValue,
    decimal CriticalValue,
    int DurationSec,
    decimal Hysteresis,
    bool IsEnabled);
