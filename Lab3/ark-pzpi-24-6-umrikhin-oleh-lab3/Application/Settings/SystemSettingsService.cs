using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Settings;

public class SystemSettingsService(IAppDbContext context, TimeProvider timeProvider) : ISystemSettingsService
{
    public async Task<SystemSettingsDto> GetAsync(CancellationToken cancellationToken)
    {
        return ToDto(await GetEntityAsync(cancellationToken));
    }

    public async Task<SystemSettingsDto> UpdateAsync(SystemSettingsDto request, CancellationToken cancellationToken)
    {
        var settings = await GetEntityAsync(cancellationToken);

        settings.AutoCreateServiceCases = request.AutoCreateServiceCases;
        settings.OfflineAfterMissedIntervals = request.OfflineAfterMissedIntervals;
        settings.MeasurementRetentionDays = request.MeasurementRetentionDays;
        settings.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;

        await context.SaveChangesAsync(cancellationToken);

        return ToDto(settings);
    }

    public async Task<SystemSettings> GetEntityAsync(CancellationToken cancellationToken)
    {
        var settings = await context.SystemSettings
            .FirstOrDefaultAsync(s => s.Id == SystemSettings.SingletonId, cancellationToken);

        if (settings is not null)
        {
            return settings;
        }

        settings = new SystemSettings { UpdatedAt = timeProvider.GetUtcNow().UtcDateTime };
        context.SystemSettings.Add(settings);
        await context.SaveChangesAsync(cancellationToken);

        return settings;
    }

    private static SystemSettingsDto ToDto(SystemSettings settings)
    {
        return new SystemSettingsDto
        {
            AutoCreateServiceCases = settings.AutoCreateServiceCases,
            OfflineAfterMissedIntervals = settings.OfflineAfterMissedIntervals,
            MeasurementRetentionDays = settings.MeasurementRetentionDays,
            UpdatedAt = settings.UpdatedAt
        };
    }
}
