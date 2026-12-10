namespace HealthGear.Domain.Entities;

/// <summary>
/// Налаштування бізнес-логіки, які керівник змінює без перезапуску сервера.
/// Таблиця завжди містить один рядок з <see cref="SingletonId"/>.
/// </summary>
public class SystemSettings
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;

    /// <summary>
    /// Чи створювати сервісний випадок автоматично після критичної аномалії.
    /// </summary>
    public bool AutoCreateServiceCases { get; set; } = true;

    /// <summary>
    /// Скільки очікуваних інтервалів телеметрії поспіль може пропустити пристрій,
    /// перш ніж зв'язок буде вважатися втраченим.
    /// </summary>
    public int OfflineAfterMissedIntervals { get; set; } = 3;

    /// <summary>Скільки днів зберігати вимірювання; старіші видаляються під час очищення.</summary>
    public int MeasurementRetentionDays { get; set; } = 365;

    public DateTime UpdatedAt { get; set; }
}
