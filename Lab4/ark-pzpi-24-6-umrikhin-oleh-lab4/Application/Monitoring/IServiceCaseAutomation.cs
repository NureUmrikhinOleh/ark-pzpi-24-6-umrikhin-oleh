using HealthGear.Domain.Entities;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Прив'язує критичні події до черги ремонтів.
/// </summary>
public interface IServiceCaseAutomation
{
    /// <summary>
    /// Прив'язує подію до активного сервісного випадку пристрою або, якщо його немає
    /// і це дозволено налаштуваннями, створює новий випадок. Зміни зберігає викликач.
    /// </summary>
    /// <returns>Створений випадок або <c>null</c>, якщо новий випадок не створювався.</returns>
    Task<ServiceCase?> AttachAsync(Device device, DeviceEvent deviceEvent, string reason, CancellationToken cancellationToken);
}
