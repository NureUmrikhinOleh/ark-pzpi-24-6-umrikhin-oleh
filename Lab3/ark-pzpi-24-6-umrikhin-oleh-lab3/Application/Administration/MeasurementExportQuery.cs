using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Administration;

public record MeasurementExportQuery
{
    [Range(1, int.MaxValue)]
    public int DeviceId { get; init; }

    /// <summary>Початок періоду (UTC). За замовчуванням — тиждень тому.</summary>
    public DateTime? From { get; init; }

    /// <summary>Кінець періоду (UTC). За замовчуванням — поточний момент.</summary>
    public DateTime? To { get; init; }
}
