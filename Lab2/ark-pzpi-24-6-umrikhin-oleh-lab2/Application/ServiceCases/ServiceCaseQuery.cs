using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

/// <summary>
/// Параметри вибірки черги ремонтів.
/// </summary>
public record ServiceCaseQuery
{
    public const int MaxPageSize = 100;

    public ServiceCaseStatus? Status { get; init; }

    public ServiceCasePriority? Priority { get; init; }

    public int? DeviceId { get; init; }

    public int? AssignedEngineerId { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 20;
}
