namespace HealthGear.Domain.Entities;

public class DeviceType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Device> Devices { get; } = new List<Device>();
    public ICollection<ThresholdRule> ThresholdRules { get; } = new List<ThresholdRule>();
}
