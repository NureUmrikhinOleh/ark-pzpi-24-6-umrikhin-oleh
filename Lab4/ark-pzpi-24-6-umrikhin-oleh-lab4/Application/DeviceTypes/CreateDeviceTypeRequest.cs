using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.DeviceTypes;

public record CreateDeviceTypeRequest
{
    /// <example>Industrial PC</example>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <example>Fanless industrial computer for production lines</example>
    [MaxLength(500)]
    public string? Description { get; init; }
}
