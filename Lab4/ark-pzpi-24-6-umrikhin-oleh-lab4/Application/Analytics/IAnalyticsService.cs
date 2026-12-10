namespace HealthGear.Application.Analytics;

/// <summary>
/// Аналіз робочих режимів пристроїв.
/// </summary>
public interface IAnalyticsService
{
    Task<DeviceStatisticsDto> GetDeviceStatisticsAsync(
        int deviceId, StatisticsQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Порівнює показники пристрою за <paramref name="windowHours"/> годин до відкриття
    /// сервісного випадку і стільки ж годин після його вирішення.
    /// </summary>
    Task<RepairComparisonDto> CompareRepairAsync(int serviceCaseId, int windowHours, CancellationToken cancellationToken);
}
