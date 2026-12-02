namespace HealthGear.Domain.Enums;

/// <summary>
/// Система одиниць, у якій користувач бачить значення вимірювань.
/// У БД значення завжди зберігаються в метричних одиницях.
/// </summary>
public enum UnitSystem
{
    Metric,
    Imperial
}
