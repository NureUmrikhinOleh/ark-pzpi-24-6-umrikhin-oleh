namespace HealthGear.Application.Analytics;

/// <summary>
/// Математичні методи обробки часових рядів вимірювань.
/// </summary>
public static class StatisticsCalculator
{
    /// <summary>
    /// Критичне значення t-статистики для рівня значущості 0,05 (двобічний критерій).
    /// Для вибірок у десятки й сотні відліків розподіл Стьюдента близький до нормального.
    /// </summary>
    public const double SignificanceThreshold = 1.96;

    public static DescriptiveStatistics? Describe(IReadOnlyCollection<double> values)
    {
        if (values.Count == 0)
        {
            return null;
        }

        var sorted = values.Order().ToArray();
        var mean = sorted.Average();

        return new DescriptiveStatistics(
            sorted.Length,
            sorted[0],
            sorted[^1],
            mean,
            StandardDeviation(sorted, mean),
            Percentile(sorted, 50),
            Percentile(sorted, 95));
    }

    /// <summary>
    /// Процентиль за методом лінійної інтерполяції між сусідніми рангами.
    /// </summary>
    /// <param name="sorted">Значення, впорядковані за зростанням.</param>
    /// <param name="percent">Процентиль від 0 до 100.</param>
    public static double Percentile(IReadOnlyList<double> sorted, double percent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);

        if (sorted.Count == 0)
        {
            throw new ArgumentException("The sample is empty.", nameof(sorted));
        }

        var rank = percent / 100 * (sorted.Count - 1);
        var lower = (int)Math.Floor(rank);
        var upper = (int)Math.Ceiling(rank);

        return sorted[lower] + (rank - lower) * (sorted[upper] - sorted[lower]);
    }

    /// <summary>
    /// t-статистика Велча для різниці середніх двох незалежних вибірок з різними дисперсіями.
    /// </summary>
    /// <returns><c>null</c>, якщо в будь-якій вибірці менше двох значень або обидві вибірки сталі.</returns>
    public static double? WelchT(DescriptiveStatistics before, DescriptiveStatistics after)
    {
        if (before.Count < 2 || after.Count < 2)
        {
            return null;
        }

        var standardError = Math.Sqrt(
            Square(before.StandardDeviation) / before.Count + Square(after.StandardDeviation) / after.Count);

        // Обидві вибірки сталі: статистика не визначена, різницю оцінюють за самими середніми.
        return standardError == 0 ? null : (after.Mean - before.Mean) / standardError;
    }

    /// <summary>
    /// Відносна зміна у відсотках; <c>null</c>, якщо початкове значення нульове.
    /// </summary>
    public static double? PercentChange(double before, double after)
    {
        return before == 0 ? null : (after - before) / Math.Abs(before) * 100;
    }

    private static double StandardDeviation(IReadOnlyList<double> values, double mean)
    {
        if (values.Count < 2)
        {
            return 0;
        }

        var sumOfSquares = values.Sum(v => Square(v - mean));
        return Math.Sqrt(sumOfSquares / (values.Count - 1));
    }

    private static double Square(double value)
    {
        return value * value;
    }
}
