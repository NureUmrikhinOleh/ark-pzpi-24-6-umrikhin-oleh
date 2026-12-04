using HealthGear.Domain.Entities;

namespace HealthGear.Application.Monitoring;

/// <summary>
/// Контроль доступності пристроїв: фіксація втрати та відновлення зв'язку.
/// </summary>
public interface IConnectivityService
{
    /// <summary>
    /// Позначає пристрій як такий, що на зв'язку. Якщо до цього зв'язок вважався втраченим,
    /// завершує подію втрати та реєструє відновлення. Зміни зберігає викликач.
    /// </summary>
    Task MarkSeenAsync(Device device, DateTime seenAtUtc, CancellationToken cancellationToken);

    /// <summary>
    /// Знаходить пристрої, які пропустили задану кількість інтервалів телеметрії, і фіксує втрату зв'язку.
    /// </summary>
    /// <returns>Кількість пристроїв, для яких зафіксовано втрату зв'язку.</returns>
    Task<int> DetectLostConnectionsAsync(CancellationToken cancellationToken);
}
