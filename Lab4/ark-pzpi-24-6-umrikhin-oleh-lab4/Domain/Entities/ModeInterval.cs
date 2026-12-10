using HealthGear.Domain.Enums;

namespace HealthGear.Domain.Entities;

/// <summary>
/// Інтервал часу, протягом якого пристрій працював в одному робочому режимі (Normal, Warning чи Critical).
/// </summary>
public class ModeInterval
{
    public long Id { get; set; }
    public int DeviceId { get; set; }
    public OperatingMode Mode { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public Device Device { get; set; } = null!;
}
