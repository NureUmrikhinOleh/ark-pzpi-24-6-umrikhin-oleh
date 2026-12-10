using HealthGear.Domain.Enums;

namespace HealthGear.Domain.Entities;

/// <summary>
/// Сервісний випадок у черзі ремонтів.
/// </summary>
public class ServiceCase
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int? AssignedEngineerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ServiceCaseStatus Status { get; set; } = ServiceCaseStatus.Open;
    public ServiceCasePriority Priority { get; set; } = ServiceCasePriority.Medium;
    public ServiceCaseSource Source { get; set; }

    /// <summary>Висновок інженера за результатами ремонту.</summary>
    public string? Verdict { get; set; }

    public DateTime OpenedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public Device Device { get; set; } = null!;

    public User? AssignedEngineer { get; set; }

    public ICollection<DeviceEvent> Events { get; } = new List<DeviceEvent>();

    public ICollection<ComponentReplacement> ComponentReplacements { get; } = new List<ComponentReplacement>();

    public ICollection<DiagnosticSummary> DiagnosticSummaries { get; } = new List<DiagnosticSummary>();
}
