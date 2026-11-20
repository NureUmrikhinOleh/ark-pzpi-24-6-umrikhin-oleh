namespace HealthGear.Domain.Entities;

/// <summary>
/// Внутрішній компонент (вузол) пристрою: блок живлення, вентилятор, плата тощо.
/// </summary>
public class Component
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ComponentType { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public DateTime InstalledAt { get; set; }
    public DateTime? RemovedAt { get; set; }
    public Device Device { get; set; } = null!;
}
