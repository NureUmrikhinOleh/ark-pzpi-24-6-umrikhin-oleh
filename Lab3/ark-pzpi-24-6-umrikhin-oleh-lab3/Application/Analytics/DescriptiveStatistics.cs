namespace HealthGear.Application.Analytics;

/// <summary>
/// Описова статистика вибірки значень.
/// </summary>
/// <param name="Count">Обсяг вибірки.</param>
/// <param name="Min">Мінімум.</param>
/// <param name="Max">Максимум.</param>
/// <param name="Mean">Середнє арифметичне.</param>
/// <param name="StandardDeviation">Вибіркове стандартне відхилення (з поправкою Бесселя).</param>
/// <param name="Median">Медіана.</param>
/// <param name="Percentile95">95-й процентиль: рівень, який величина не перевищувала 95 % часу.</param>
public record DescriptiveStatistics(
    int Count,
    double Min,
    double Max,
    double Mean,
    double StandardDeviation,
    double Median,
    double Percentile95);
