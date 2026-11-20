namespace HealthGear.Application.ThresholdRules;

public record ThresholdRuleFilter
{
    public int? DeviceTypeId { get; init; }

    public int? MetricId { get; init; }
}
