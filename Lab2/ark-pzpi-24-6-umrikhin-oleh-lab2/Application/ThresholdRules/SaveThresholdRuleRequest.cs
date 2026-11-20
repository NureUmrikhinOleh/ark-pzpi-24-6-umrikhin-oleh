using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.ThresholdRules;

/// <summary>
/// Дані порогового правила для створення або повного оновлення.
/// </summary>
/// <remarks>
/// Якщо критичний поріг більший за попереджувальний, правило контролює перевищення (перегрів);
/// якщо менший — зниження величини (просідання напруги, зупинка вентилятора).
/// </remarks>
public record SaveThresholdRuleRequest
{
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int DeviceTypeId { get; init; }

    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int MetricId { get; init; }

    /// <example>70</example>
    [Range(-99_999_999.9999, 99_999_999.9999)]
    public decimal WarningValue { get; init; }

    /// <example>85</example>
    [Range(-99_999_999.9999, 99_999_999.9999)]
    public decimal CriticalValue { get; init; }

    /// <summary>Мінімальна тривалість виходу за поріг, с.</summary>
    /// <example>60</example>
    [Range(0, 86_400)]
    public int DurationSec { get; init; }

    /// <summary>Гістерезис в одиницях метрики.</summary>
    /// <example>3</example>
    [Range(0, 99_999_999.9999)]
    public decimal Hysteresis { get; init; }

    public bool IsEnabled { get; init; } = true;
}
