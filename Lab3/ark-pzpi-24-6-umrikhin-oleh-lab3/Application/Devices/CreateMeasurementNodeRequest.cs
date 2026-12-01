using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Devices;

public record CreateMeasurementNodeRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int MetricId { get; init; }

    /// <summary>Код вузла, унікальний у межах пристрою; зберігається у верхньому регістрі.</summary>
    /// <example>T2</example>
    [Required]
    [MaxLength(30)]
    public string Code { get; init; } = string.Empty;
}
