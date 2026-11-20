using HealthGear.Domain.Enums;

namespace HealthGear.Domain.Entities;

public class DeviceEvent
{
    public long Id { get; set; }
    public int DeviceId { get; set; }
    public int? RuleId { get; set; }
    public int? ServiceCaseId { get; set; }
    public DeviceEventType EventType { get; set; }
    public EventSeverity Severity { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public Device Device { get; set; } = null!;
    public ThresholdRule? Rule { get; set; }
    public ServiceCase? ServiceCase { get; set; }
}
