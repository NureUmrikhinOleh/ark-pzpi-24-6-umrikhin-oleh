using System.Linq.Expressions;
using HealthGear.Domain.Entities;

namespace HealthGear.Application.ThresholdRules;

public record ThresholdRuleDto(
    int Id,
    int DeviceTypeId,
    string DeviceTypeName,
    int MetricId,
    string MetricCode,
    string Unit,
    decimal WarningValue,
    decimal CriticalValue,
    int DurationSec,
    decimal Hysteresis,
    bool IsEnabled)
{
    public static Expression<Func<ThresholdRule, ThresholdRuleDto>> Projection => rule => new ThresholdRuleDto(
        rule.Id,
        rule.DeviceTypeId,
        rule.DeviceType.Name,
        rule.MetricId,
        rule.Metric.Code,
        rule.Metric.Unit,
        rule.WarningValue,
        rule.CriticalValue,
        rule.DurationSec,
        rule.Hysteresis,
        rule.IsEnabled);
}
