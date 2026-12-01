using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

/// <summary>
/// Дані для створення сервісного випадку вручну.
/// </summary>
public record CreateServiceCaseRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int DeviceId { get; init; }

    /// <example>Fan noise reported by client</example>
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    /// <example>High</example>
    [EnumDataType(typeof(ServiceCasePriority))]
    public ServiceCasePriority Priority { get; init; } = ServiceCasePriority.Medium;
}
