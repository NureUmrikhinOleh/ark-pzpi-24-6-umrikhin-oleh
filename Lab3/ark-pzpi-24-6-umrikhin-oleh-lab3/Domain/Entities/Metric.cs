namespace HealthGear.Domain.Entities;

/// <summary>
/// Вимірювана фізична величина (температура, напруга, струм, оберти вентилятора).
/// Значення зберігаються в одиницях, указаних у полі <see cref="Unit"/>.
/// </summary>
public class Metric
{
    public int Id { get; set; }
    /// <summary>Короткий унікальний код, наприклад <c>TEMP</c>.</summary>
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public ICollection<MeasurementNode> MeasurementNodes { get; } = new List<MeasurementNode>();
    public ICollection<ThresholdRule> ThresholdRules { get; } = new List<ThresholdRule>();
}
