using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Measurements;

/// <summary>
/// Параметри вибірки часового ряду вимірювань.
/// </summary>
public record MeasurementQuery
{
    public const int MaxPageSize = 1000;

    /// <summary>Код метрики, наприклад <c>TEMP</c>.</summary>
    public string? Metric { get; init; }

    /// <summary>Код вузла, наприклад <c>T1</c>; потрібен, якщо на пристрої кілька датчиків однієї метрики.</summary>
    public string? NodeCode { get; init; }

    /// <summary>Початок інтервалу (UTC, включно). За замовчуванням — добу тому.</summary>
    public DateTime? From { get; init; }

    /// <summary>Кінець інтервалу (UTC, не включно). За замовчуванням — поточний момент.</summary>
    public DateTime? To { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 100;
}
