using System.ComponentModel.DataAnnotations;

namespace HealthGear.BackgroundServices;

/// <summary>
/// Параметри фонових перевірок (розділ <c>Monitoring</c> конфігурації).
/// </summary>
public class MonitoringOptions
{
    public const string SectionName = "Monitoring";

    /// <summary>Як часто перевіряти, чи не втратили пристрої зв'язок.</summary>
    [Range(5, 3600)]
    public int ConnectivityCheckIntervalSec { get; init; } = 30;
}
