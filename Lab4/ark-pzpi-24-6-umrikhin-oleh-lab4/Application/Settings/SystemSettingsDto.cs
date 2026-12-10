using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Settings;

/// <summary>
/// Налаштування бізнес-логіки системи.
/// </summary>
public record SystemSettingsDto
{
    /// <summary>Чи створювати сервісний випадок автоматично після критичної аномалії.</summary>
    public bool AutoCreateServiceCases { get; init; }

    /// <summary>Кількість пропущених інтервалів телеметрії, після якої зв'язок вважається втраченим.</summary>
    /// <example>3</example>
    [Range(1, 100)]
    public int OfflineAfterMissedIntervals { get; init; }

    /// <summary>Строк зберігання вимірювань у днях.</summary>
    /// <example>365</example>
    [Range(1, 3650)]
    public int MeasurementRetentionDays { get; init; }

    public DateTime UpdatedAt { get; init; }
}
