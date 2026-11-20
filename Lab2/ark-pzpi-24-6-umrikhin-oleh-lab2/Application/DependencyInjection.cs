using HealthGear.Application.Companies;
using HealthGear.Application.Devices;
using HealthGear.Application.DeviceTypes;
using HealthGear.Application.Measurements;
using HealthGear.Application.Metrics;
using HealthGear.Application.ServiceCases;
using HealthGear.Application.Telemetry;
using HealthGear.Application.ThresholdRules;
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

        return services;
    }
}
