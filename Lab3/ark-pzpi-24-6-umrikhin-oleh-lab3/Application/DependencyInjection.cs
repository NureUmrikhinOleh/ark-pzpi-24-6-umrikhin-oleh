using HealthGear.Application.Administration;
using HealthGear.Application.Analytics;
using HealthGear.Application.Auth;
using HealthGear.Application.Companies;
using HealthGear.Application.Devices;
using HealthGear.Application.Diagnostics;
using HealthGear.Application.DeviceTypes;
using HealthGear.Application.Measurements;
using HealthGear.Application.Metrics;
using HealthGear.Application.Monitoring;
using HealthGear.Application.ServiceCases;
using HealthGear.Application.Settings;
using HealthGear.Application.Telemetry;
using HealthGear.Application.ThresholdRules;
using HealthGear.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace HealthGear.Application;

/// <summary>
/// Реєстрація сервісів шару Application у контейнері залежностей.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMetricService, MetricService>();
        services.AddScoped<IDeviceTypeService, DeviceTypeService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IDeviceService, DeviceService>();
        services.AddScoped<ITelemetryService, TelemetryService>();
        services.AddScoped<IMeasurementService, MeasurementService>();
        services.AddScoped<IThresholdRuleService, ThresholdRuleService>();
        services.AddScoped<IServiceCaseService, ServiceCaseService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISystemSettingsService, SystemSettingsService>();
        services.AddScoped<IConnectivityService, ConnectivityService>();
        services.AddScoped<IOperatingModeTracker, OperatingModeTracker>();
        services.AddScoped<IServiceCaseAutomation, ServiceCaseAutomation>();
        services.AddScoped<IAnomalyDetectionService, AnomalyDetectionService>();
        services.AddScoped<IDeviceEventService, DeviceEventService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IDiagnosticSummaryService, DiagnosticSummaryService>();
        services.AddScoped<IConfigurationTransferService, ConfigurationTransferService>();
        services.AddScoped<IDataExportService, DataExportService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();

        return services;
    }
}
