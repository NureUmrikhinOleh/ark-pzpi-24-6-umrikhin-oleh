namespace HealthGear.Application.Monitoring;

/// <summary>
/// Веде історію робочих режимів пристрою (таблиця ModeInterval).
/// </summary>
public interface IOperatingModeTracker
{
    /// <summary>
    /// Перераховує поточний режим пристрою за відкритими аномаліями і, якщо режим змінився,
    /// закриває попередній інтервал та відкриває новий. Зміни зберігає викликач.
    /// </summary>
    Task UpdateAsync(int deviceId, DateTime atUtc, CancellationToken cancellationToken);
}
