using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Telemetry;

/// <summary>
/// Один відлік у пакеті телеметрії.
/// </summary>
public record TelemetryReadingRequest
{
    /// <summary>Код вузла вимірювання пристрою.</summary>
    /// <example>T1</example>
    [Required]
    [MaxLength(30)]
    public required string NodeCode { get; init; }

    /// <summary>Порядковий номер відліку на пристрої.</summary>
    /// <example>1042</example>
    [Range(0, long.MaxValue)]
    public required long Seq { get; init; }

    /// <summary>Час вимірювання в UTC.</summary>
    /// <example>2026-11-19T10:15:00Z</example>
    public required DateTime MeasuredAt { get; init; }

    /// <summary>Значення в одиницях метрики вузла.</summary>
    /// <example>71.25</example>
    [Range(-99_999_999.9999, 99_999_999.9999)]
    public required decimal Value { get; init; }
}
