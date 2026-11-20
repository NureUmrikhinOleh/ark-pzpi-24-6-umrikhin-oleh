namespace HealthGear.Domain.Entities;

/// <summary>
/// конкретний датчик (канал вимірювання) на конкретному пристрої
/// </summary>
public class MeasurementNode
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int MetricId { get; set; }

    /// <summary>
    /// Код вузла, унікальний у межах пристрою (наприклад, <c>T1</c>).
    /// За ним IoT-клієнт адресує відліки в пакеті телеметрії.
    /// </summary>
    public string Code { get; set; } = string.Empty;
    public Device Device { get; set; } = null!;
    public Metric Metric { get; set; } = null!;
    public ICollection<Measurement> Measurements { get; } = new List<Measurement>();
}
