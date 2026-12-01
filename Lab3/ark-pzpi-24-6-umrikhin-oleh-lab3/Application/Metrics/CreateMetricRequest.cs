using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Metrics;
public record CreateMetricRequest
{
    /// <summary>Унікальний код метрики; зберігається у верхньому регістрі.</summary>
    /// <example>HUM</example>
    [Required]
    [MaxLength(30)]
    public string Code { get; init; } = string.Empty;

    /// <example>Relative humidity</example>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    /// <example>%</example>
    [Required]
    [MaxLength(20)]
    public string Unit { get; init; } = string.Empty;
}
