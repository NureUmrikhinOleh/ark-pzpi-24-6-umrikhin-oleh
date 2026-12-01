using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

public record ChangeServiceCaseStatusRequest
{
    /// <example>InProgress</example>
    [EnumDataType(typeof(ServiceCaseStatus))]
    public required ServiceCaseStatus Status { get; init; }

    /// <summary>Висновок інженера; обов'язковий під час переходу в стан Resolved, якщо ще не заданий.</summary>
    /// <example>Replaced the case fan; temperature back to normal</example>
    [MaxLength(1000)]
    public string? Verdict { get; init; }
}
