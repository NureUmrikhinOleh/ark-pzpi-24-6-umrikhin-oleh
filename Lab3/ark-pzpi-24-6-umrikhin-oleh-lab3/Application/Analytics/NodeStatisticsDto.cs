namespace HealthGear.Application.Analytics;

/// <param name="NodeCode">Код вузла вимірювання.</param>
/// <param name="MetricCode">Код метрики.</param>
/// <param name="MetricName">Назва метрики.</param>
/// <param name="Unit">Одиниця виміру в системі одиниць користувача.</param>
/// <param name="Statistics">Описова статистика значень; <c>null</c>, якщо відліків за період немає.</param>
/// <param name="ReceivedCount">Кількість отриманих коректних відліків.</param>
/// <param name="ExpectedCount">Очікувана кількість відліків за інтервалом телеметрії пристрою.</param>
/// <param name="CompletenessPercent">Повнота даних: частка отриманих відліків від очікуваних.</param>
/// <param name="MissingBySequence">Кількість відліків, пропущених за порядковими номерами.</param>
public record NodeStatisticsDto(
    string NodeCode,
    string MetricCode,
    string MetricName,
    string Unit,
    DescriptiveStatistics? Statistics,
    int ReceivedCount,
    int ExpectedCount,
    double CompletenessPercent,
    long MissingBySequence);
