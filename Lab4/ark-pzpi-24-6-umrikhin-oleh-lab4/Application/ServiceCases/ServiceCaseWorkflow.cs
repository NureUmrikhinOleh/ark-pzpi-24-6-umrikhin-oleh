using HealthGear.Domain.Enums;

namespace HealthGear.Application.ServiceCases;

/// <summary>
/// Дозволені переходи між станами сервісного випадку.
/// </summary>
public static class ServiceCaseWorkflow
{
    private static readonly Dictionary<ServiceCaseStatus, ServiceCaseStatus[]> AllowedTransitions = new()
    {
        // Відкритий випадок можна закрити без ремонту, якщо тривога виявилася хибною.
        [ServiceCaseStatus.Open] = [ServiceCaseStatus.InProgress, ServiceCaseStatus.Closed],
        [ServiceCaseStatus.InProgress] = [ServiceCaseStatus.Resolved],
        // Якщо після ремонту проблема повторилася, випадок повертається в роботу.
        [ServiceCaseStatus.Resolved] = [ServiceCaseStatus.InProgress, ServiceCaseStatus.Closed],
        [ServiceCaseStatus.Closed] = []
    };

    public static bool CanTransition(ServiceCaseStatus from, ServiceCaseStatus to)
    {
        return AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);
    }
}
