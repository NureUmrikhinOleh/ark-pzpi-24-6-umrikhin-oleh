using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Monitoring;

public record DeviceEventQuery
{
    public const int MaxPageSize = 200;

    public DeviceEventType? EventType { get; init; }

    public EventSeverity? Severity { get; init; }

    /// <summary>Лише незавершені події.</summary>
    public bool OnlyActive { get; init; }

    public DateTime? From { get; init; }

    public DateTime? To { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 50;
}
