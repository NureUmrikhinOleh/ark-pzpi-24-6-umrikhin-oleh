namespace HealthGear.Domain.Entities;

/// <summary>
/// Порогове правило для пари «тип пристрою — метрика», за яким виявляються аномалії.
/// </summary>
public class ThresholdRule
{
    public int Id { get; set; }
    public int MetricId { get; set; }
    public int DeviceTypeId { get; set; }
    public decimal WarningValue { get; set; }
    public decimal CriticalValue { get; set; }
    public int DurationSec { get; set; }

    /// <summary>
    /// Гістерезис: на скільки величина має повернутися нижче порогу, щоб подію було закрито.
    /// </summary>
    public decimal Hysteresis { get; set; }
    public bool IsEnabled { get; set; } = true;
    public Metric Metric { get; set; } = null!;
    public DeviceType DeviceType { get; set; } = null!;
    public ICollection<DeviceEvent> DeviceEvents { get; } = new List<DeviceEvent>();
}
