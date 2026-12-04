using HealthGear.Domain.Enums;

namespace HealthGear.Application.Common.Localization;

/// <summary>
/// Переводить значення з метричних одиниць, у яких вони зберігаються, у систему одиниць користувача.
/// </summary>
/// <remarks>
/// Серед метрик системи від системи одиниць залежить лише температура (°C → °F);
/// вольти, ампери й оберти за хвилину однакові в метричній та імперській системах.
/// </remarks>
public static class UnitConverter
{
    private const string Celsius = "°C";
    private const string Fahrenheit = "°F";

    public static string GetDisplayUnit(string storedUnit, UnitSystem unitSystem)
    {
        return IsCelsiusToFahrenheit(storedUnit, unitSystem) ? Fahrenheit : storedUnit;
    }

    /// <summary>Переводить абсолютне значення (рівень, середнє, процентиль).</summary>
    public static double ConvertValue(double value, string storedUnit, UnitSystem unitSystem)
    {
        return IsCelsiusToFahrenheit(storedUnit, unitSystem) ? value * 9 / 5 + 32 : value;
    }

    /// <summary>
    /// Переводить різницю або розкид (стандартне відхилення, зміна середнього):
    /// для них зсув шкали +32 не застосовується, лише масштаб.
    /// </summary>
    public static double ConvertDifference(double difference, string storedUnit, UnitSystem unitSystem)
    {
        return IsCelsiusToFahrenheit(storedUnit, unitSystem) ? difference * 9 / 5 : difference;
    }

    private static bool IsCelsiusToFahrenheit(string storedUnit, UnitSystem unitSystem)
    {
        return unitSystem == UnitSystem.Imperial && storedUnit == Celsius;
    }
}
