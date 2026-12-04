namespace HealthGear.Application.Monitoring;

/// <summary>
/// Підсумок аналізу нових відліків пороговими правилами.
/// </summary>
/// <param name="OpenedEventIds">Нові аномалії.</param>
/// <param name="EscalatedEventIds">Аномалії, що перейшли з рівня попередження до критичного.</param>
/// <param name="ClosedEventIds">Аномалії, завершені після повернення величини в норму.</param>
/// <param name="CreatedServiceCaseIds">Сервісні випадки, створені автоматично.</param>
public record AnomalyProcessingResult(
    IReadOnlyList<long> OpenedEventIds,
    IReadOnlyList<long> EscalatedEventIds,
    IReadOnlyList<long> ClosedEventIds,
    IReadOnlyList<int> CreatedServiceCaseIds)
{
    public static AnomalyProcessingResult Empty { get; } = new([], [], [], []);
}
