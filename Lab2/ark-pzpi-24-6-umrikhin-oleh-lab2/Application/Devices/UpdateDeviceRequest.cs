using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Devices;

/// <summary>
/// Дані для оновлення пристрою. Серійний номер не змінюється: він ідентифікує фізичний пристрій.
/// </summary>
public record UpdateDeviceRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int CompanyId { get; init; }

    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int DeviceTypeId { get; init; }

    /// <example>Test server (rack 3)</example>
    [Required]
    [MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    /// <example>Server room 1, rack 3</example>
    [MaxLength(200)]
    public string? Location { get; init; }

    /// <example>30</example>
    [Range(DeviceLimits.MinTelemetryIntervalSec, DeviceLimits.MaxTelemetryIntervalSec)]
    public int TelemetryIntervalSec { get; init; } = 60;
}
