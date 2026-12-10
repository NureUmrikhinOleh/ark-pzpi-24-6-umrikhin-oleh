namespace HealthGear.Domain.Entities;

/// <summary>
/// Одне значення величини, виміряне вузлом пристрою в певний момент часу.
/// </summary>
public class Measurement
{
    public long Id { get; set; }
    public int NodeId { get; set; }
    /// <summary>
    /// Порядковий номер вимірювання на пристрої; пропуски в нумерації свідчать про втрату даних.
    /// </summary>
    public long Seq { get; set; }
    public DateTime MeasuredAt { get; set; }
    public decimal Value { get; set; }
    public bool IsValid { get; set; } = true;
    public MeasurementNode Node { get; set; } = null!;
}
