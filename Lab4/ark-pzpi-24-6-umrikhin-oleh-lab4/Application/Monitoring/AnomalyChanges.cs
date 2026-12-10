using HealthGear.Domain.Entities;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Зміни, внесені аналізом пакета. Ідентифікатори нових записів з'являються лише після збереження,
/// тому результат для клієнта формується методом <see cref="ToResult"/> після <c>SaveChangesAsync</c>.
/// </summary>
public class AnomalyChanges
{
    public List<DeviceEvent> Opened { get; } = [];

    public List<DeviceEvent> Escalated { get; } = [];

    public List<DeviceEvent> Closed { get; } = [];

    public List<ServiceCase> CreatedServiceCases { get; } = [];

    public AnomalyProcessingResult ToResult()
    {
        return new AnomalyProcessingResult(
            Opened.Select(e => e.Id).ToList(),
            Escalated.Select(e => e.Id).ToList(),
            Closed.Select(e => e.Id).ToList(),
            CreatedServiceCases.Select(c => c.Id).ToList());
    }
}
