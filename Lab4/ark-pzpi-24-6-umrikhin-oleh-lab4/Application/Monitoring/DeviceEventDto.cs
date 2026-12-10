using System.Linq.Expressions;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Monitoring;

public record DeviceEventDto(
    long Id,
    int DeviceId,
    DeviceEventType EventType,
    EventSeverity Severity,
    int? RuleId,
    string? MetricCode,
    int? ServiceCaseId,
    DateTime StartedAt,
    DateTime? EndedAt)
{
    public static Expression<Func<DeviceEvent, DeviceEventDto>> Projection => deviceEvent => new DeviceEventDto(
        deviceEvent.Id,
        deviceEvent.DeviceId,
        deviceEvent.EventType,
        deviceEvent.Severity,
        deviceEvent.RuleId,
        deviceEvent.Rule == null ? null : deviceEvent.Rule.Metric.Code,
        deviceEvent.ServiceCaseId,
        deviceEvent.StartedAt,
        deviceEvent.EndedAt);
}
