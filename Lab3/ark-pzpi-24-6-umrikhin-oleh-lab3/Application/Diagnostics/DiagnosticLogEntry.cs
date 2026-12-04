using HealthGear.Domain.Enums;

namespace HealthGear.Application.Diagnostics;

/// <summary>
/// Один запис діагностичного журналу, на який може посилатися підсумок.
/// </summary>
public record DiagnosticLogEntry(
    long EventId,
    DeviceEventType EventType,
    EventSeverity Severity,
    string? MetricCode,
    DateTime StartedAt,
    DateTime? EndedAt)
{
    /// <summary>Посилання на запис у тексті підсумку, наприклад <c>[E42]</c>.</summary>
    public string Reference => $"[E{EventId}]";

    public TimeSpan? Duration => EndedAt - StartedAt;

    /// <summary>
    /// Рядок журналу для мовної моделі: посилання, час, тип, серйозність, метрика, тривалість.
    /// </summary>
    public string ToLogLine()
    {
        var ended = EndedAt is null ? "ongoing" : $"ended {EndedAt:yyyy-MM-dd HH:mm:ss}Z";
        return $"{Reference} {StartedAt:yyyy-MM-dd HH:mm:ss}Z {EventType} severity={Severity} "
               + $"metric={MetricCode ?? "-"} {ended}";
    }
}
