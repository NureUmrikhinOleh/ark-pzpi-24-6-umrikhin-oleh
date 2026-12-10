namespace HealthGear.Application.Measurements;

/// <summary>
/// Відлік у тому вигляді, в якому він зберігається в БД (метричні одиниці, UTC).
/// </summary>
public record StoredMeasurement(
    long Id,
    string NodeCode,
    string MetricCode,
    string Unit,
    long Seq,
    DateTime MeasuredAt,
    decimal Value,
    bool IsValid);
