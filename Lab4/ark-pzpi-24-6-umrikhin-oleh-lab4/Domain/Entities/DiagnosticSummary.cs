namespace HealthGear.Domain.Entities;

/// <summary>
/// Підсумок діагностичного журналу, сформований мовною моделлю.
/// </summary>
public class DiagnosticSummary
{
    public int Id { get; set; }
    public int ServiceCaseId { get; set; }
    public string SummaryText { get; set; } = string.Empty;

    /// <summary>
    /// Хто сформував текст: назва мовної моделі або <c>rule-based</c>, якщо модель була недоступна.
    /// </summary>
    public string GeneratedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ServiceCase ServiceCase { get; set; } = null!;

    /// <summary>
    /// Події, на які посилається підсумок; підтверджують кожен висновок моделі.
    /// </summary>
    public ICollection<SummaryReference> References { get; } = new List<SummaryReference>();
}
