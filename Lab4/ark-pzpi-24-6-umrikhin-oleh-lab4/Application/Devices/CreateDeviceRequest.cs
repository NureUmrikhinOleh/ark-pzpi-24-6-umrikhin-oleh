using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Devices;

public record CreateDeviceRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int CompanyId { get; init; }

    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int DeviceTypeId { get; init; }

    /// <example>SRV-0002</example>
    [Required]
    [MaxLength(64)]
    public string SerialNumber { get; init; } = string.Empty;

    /// <example>Backup server</example>
    [Required]
    [MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    /// <example>Server room 2</example>
    [MaxLength(200)]
    public string? Location { get; init; }

    /// <summary>Очікуваний інтервал передавання телеметрії, с.</summary>
    /// <example>60</example>
    [Range(DeviceLimits.MinTelemetryIntervalSec, DeviceLimits.MaxTelemetryIntervalSec)]
    public int TelemetryIntervalSec { get; init; } = 60;
}
