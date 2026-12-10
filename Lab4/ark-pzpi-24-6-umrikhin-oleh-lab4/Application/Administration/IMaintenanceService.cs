namespace HealthGear.Application.Administration;

public interface IMaintenanceService
{
    /// <summary>
    /// Видаляє вимірювання, старші за строк зберігання з налаштувань системи.
    /// </summary>
    Task<CleanupResultDto> DeleteExpiredMeasurementsAsync(CancellationToken cancellationToken);
}
