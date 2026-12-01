namespace HealthGear.Domain.Entities;

public class SummaryReference
{
    public int Id { get; set; }
    public int SummaryId { get; set; }
    public long DeviceEventId { get; set; }
    public DiagnosticSummary Summary { get; set; } = null!;
    public DeviceEvent DeviceEvent { get; set; } = null!;
}
