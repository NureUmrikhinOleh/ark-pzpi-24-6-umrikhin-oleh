using HealthGear.Domain.Entities;

namespace HealthGear.Application.Monitoring;

public interface IAnomalyDetectionService
{
    /// <summary>
    /// Аналізує відліки пристрою з інтервалу нового пакета. Зміни (події, випадки, режими)
    /// додаються до контексту й зберігаються викликачем разом із самими відліками.
    /// </summary>
    Task<AnomalyChanges> ProcessAsync(
        Device device, DateTime batchFromUtc, DateTime batchToUtc, CancellationToken cancellationToken);
}
