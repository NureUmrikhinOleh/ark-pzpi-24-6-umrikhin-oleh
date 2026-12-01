using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Telemetry;

/// <summary>
/// Пакет відліків, накопичених IoT-пристроєм у локальному буфері.
/// </summary>
public record TelemetryBatchRequest
{
    /// <summary>
    /// Обмежує розмір одного запиту; більший буфер пристрій надсилає кількома пакетами.
    /// </summary>
    public const int MaxReadings = 500;

    [Required]
    [MinLength(1)]
    [MaxLength(MaxReadings)]
    public required IReadOnlyList<TelemetryReadingRequest> Readings { get; init; }
}
