using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

/// <summary>
/// Дані для оновлення сервісного випадку.
/// </summary>
public record UpdateServiceCaseRequest
{
    /// <example>Overheating of SRV-0001</example>
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    /// <example>Critical</example>
    [EnumDataType(typeof(ServiceCasePriority))]
    public ServiceCasePriority Priority { get; init; } = ServiceCasePriority.Medium;

    /// <example>Fan bearing worn out</example>
    [MaxLength(1000)]
    public string? Verdict { get; init; }
}
