using HealthGear.Domain.Enums;

namespace HealthGear.Domain.Entities;

public class Device
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DeviceTypeId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public ConnectionStatus ConnectionStatus { get; set; } = ConnectionStatus.Unknown;
    public DateTime? LastSeenAt { get; set; }

    /// <summary>Очікуваний інтервал передавання телеметрії в секундах.</summary>
    public int TelemetryIntervalSec { get; set; }

    /// <summary>
    /// Хеш ключа доступу пристрою. Сам ключ видається лише один раз під час реєстрації.
    /// </summary>
    public string ApiKeyHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public Company Company { get; set; } = null!;
    public DeviceType DeviceType { get; set; } = null!;
    public ICollection<MeasurementNode> MeasurementNodes { get; } = new List<MeasurementNode>();
    public ICollection<Component> Components { get; } = new List<Component>();
    public ICollection<ModeInterval> ModeIntervals { get; } = new List<ModeInterval>();
    public ICollection<DeviceEvent> Events { get; } = new List<DeviceEvent>();
    public ICollection<ServiceCase> ServiceCases { get; } = new List<ServiceCase>();
}
