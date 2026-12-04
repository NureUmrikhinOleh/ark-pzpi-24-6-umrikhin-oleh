using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Settings;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Monitoring;

public class ServiceCaseAutomation(
    IAppDbContext context,
    ISystemSettingsService settingsService,
    TimeProvider timeProvider) : IServiceCaseAutomation
{
    private const int MaxTitleLength = 200;

    public async Task<ServiceCase?> AttachAsync(
        Device device, DeviceEvent deviceEvent, string reason, CancellationToken cancellationToken)
    {
        // Повторні критичні події того самого пристрою не множать заявки:
        // вони додаються до вже відкритого випадку як додаткові докази.
        var activeCase = context.ServiceCases.Local.FirstOrDefault(c => c.DeviceId == device.Id && IsActive(c.Status))
            ?? await context.ServiceCases
                .Where(c => c.DeviceId == device.Id
                            && (c.Status == ServiceCaseStatus.Open || c.Status == ServiceCaseStatus.InProgress))
                .OrderByDescending(c => c.OpenedAt)
                .FirstOrDefaultAsync(cancellationToken);

        if (activeCase is not null)
        {
            deviceEvent.ServiceCase = activeCase;
            return null;
        }

        var settings = await settingsService.GetEntityAsync(cancellationToken);
        if (!settings.AutoCreateServiceCases)
        {
            return null;
        }

        var serviceCase = new ServiceCase
        {
            DeviceId = device.Id,
            Title = Truncate($"{reason} on {device.SerialNumber}"),
            Status = ServiceCaseStatus.Open,
            Priority = ServiceCasePriority.Critical,
            Source = ServiceCaseSource.Automatic,
            OpenedAt = timeProvider.GetUtcNow().UtcDateTime
        };

        context.ServiceCases.Add(serviceCase);
        deviceEvent.ServiceCase = serviceCase;

        return serviceCase;
    }

    private static bool IsActive(ServiceCaseStatus status)
    {
        return status is ServiceCaseStatus.Open or ServiceCaseStatus.InProgress;
    }

    private static string Truncate(string title)
    {
        return title.Length <= MaxTitleLength ? title : title[..MaxTitleLength];
    }
}
