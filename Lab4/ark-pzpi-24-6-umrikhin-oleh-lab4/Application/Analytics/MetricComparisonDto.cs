namespace HealthGear.Application.Analytics;

/// <param name="NodeCode">Код вузла вимірювання.</param>
/// <param name="MetricCode">Код метрики.</param>
/// <param name="Unit">Одиниця виміру в системі одиниць користувача.</param>
/// <param name="Before">Статистика періоду до ремонту.</param>
/// <param name="After">Статистика періоду після ремонту.</param>
/// <param name="MeanChange">Зміна середнього (після мінус до).</param>
/// <param name="PercentChange">Відносна зміна середнього у відсотках.</param>
/// <param name="WelchT">t-статистика Велча для різниці середніх.</param>
/// <param name="IsSignificant">Чи статистично значуща зміна на рівні 0,05.</param>
/// <param name="Assessment">Висновок про вплив ремонту на величину.</param>
public record MetricComparisonDto(
    string NodeCode,
    string MetricCode,
    string Unit,
    DescriptiveStatistics? Before,
    DescriptiveStatistics? After,
    double? MeanChange,
    double? PercentChange,
    double? WelchT,
    bool IsSignificant,
    RepairAssessment Assessment);
