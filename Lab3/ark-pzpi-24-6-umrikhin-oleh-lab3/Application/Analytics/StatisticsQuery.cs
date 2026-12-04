namespace HealthGear.Application.Analytics;

public record StatisticsQuery
{
    /// <summary>Початок періоду (UTC). За замовчуванням — добу тому.</summary>
    public DateTime? From { get; init; }

    /// <summary>Кінець періоду (UTC). За замовчуванням — поточний момент.</summary>
    public DateTime? To { get; init; }
}
