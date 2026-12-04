using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Математичні правила порівняння відліку з пороговим правилом.
/// </summary>
/// <remarks>
/// Напрямок правила визначається співвідношенням порогів: якщо критичний поріг вищий
/// за поріг попередження, небезпечним є зростання величини (перегрівання);
/// якщо нижчий — її спадання (просідання напруги, зупинка вентилятора).
/// </remarks>
public static class ThresholdEvaluator
{
    public static bool IsUpperBound(ThresholdRule rule)
    {
        return rule.CriticalValue >= rule.WarningValue;
    }

    /// <summary>
    /// Визначає робочий режим, якому відповідає значення.
    /// </summary>
    public static OperatingMode Classify(decimal value, ThresholdRule rule)
    {
        if (IsBeyond(value, rule.CriticalValue, rule))
        {
            return OperatingMode.Critical;
        }

        return IsBeyond(value, rule.WarningValue, rule) ? OperatingMode.Warning : OperatingMode.Normal;
    }

    /// <summary>
    /// Чи повернулося значення в норму з урахуванням гістерезису.
    /// </summary>
    /// <remarks>
    /// Без гістерезису значення, що коливається біля порогу, відкривало б і закривало подію
    /// на кожному відліку. Тому подія закривається лише тоді, коли величина відступила
    /// від порогу попередження щонайменше на значення гістерезису.
    /// </remarks>
    public static bool IsRecovered(decimal value, ThresholdRule rule)
    {
        return IsUpperBound(rule)
            ? value < rule.WarningValue - rule.Hysteresis
            : value > rule.WarningValue + rule.Hysteresis;
    }

    public static EventSeverity ToSeverity(OperatingMode mode)
    {
        return mode switch
        {
            OperatingMode.Critical => EventSeverity.Critical,
            OperatingMode.Warning => EventSeverity.Warning,
            _ => EventSeverity.Info
        };
    }

    public static OperatingMode ToMode(EventSeverity severity)
    {
        return severity switch
        {
            EventSeverity.Critical => OperatingMode.Critical,
            EventSeverity.Warning => OperatingMode.Warning,
            _ => OperatingMode.Normal
        };
    }

    private static bool IsBeyond(decimal value, decimal threshold, ThresholdRule rule)
    {
        return IsUpperBound(rule) ? value >= threshold : value <= threshold;
    }
}
