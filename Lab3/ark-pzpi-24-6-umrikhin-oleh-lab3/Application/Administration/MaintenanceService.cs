using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Settings;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Administration;

public class MaintenanceService(
    IAppDbContext context,
    ISystemSettingsService settingsService,
    TimeProvider timeProvider) : IMaintenanceService
{
    public async Task<CleanupResultDto> DeleteExpiredMeasurementsAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetEntityAsync(cancellationToken);
        var olderThan = timeProvider.GetUtcNow().UtcDateTime.AddDays(-settings.MeasurementRetentionDays);

        // Масове видалення одним SQL-запитом без завантаження записів у пам'ять.
        var deleted = await context.Measurements
            .Where(m => m.MeasuredAt < olderThan)
            .ExecuteDeleteAsync(cancellationToken);

        return new CleanupResultDto(deleted, olderThan);
    }
}
