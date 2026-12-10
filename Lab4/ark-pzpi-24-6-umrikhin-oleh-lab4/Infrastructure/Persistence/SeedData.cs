using HealthGear.Application.Common.Security;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;

namespace HealthGear.Infrastructure.Persistence;

internal static class SeedData
{
    /// <summary>
    /// Ключ доступу тестового пристрою для перевірки прийому телеметрії у Swagger.
    /// У БД зберігається лише його хеш.
    /// </summary>
    public const string TestDeviceApiKey = "hg-test-device-key-0001";

    public const int TemperatureMetricId = 1;
    public const int VoltageMetricId = 2;
    public const int CurrentMetricId = 3;
    public const int FanSpeedMetricId = 4;

    public const int ServerDeviceTypeId = 1;
    public const int TestCompanyId = 1;
    public const int TestDeviceId = 1;

    public static Metric[] Metrics =>
    [
        new() { Id = TemperatureMetricId, Code = "TEMP", Name = "Temperature", Unit = "°C" },
        new() { Id = VoltageMetricId, Code = "VOLT", Name = "Supply voltage", Unit = "V" },
        new() { Id = CurrentMetricId, Code = "CURR", Name = "Supply current", Unit = "A" },
        new() { Id = FanSpeedMetricId, Code = "FAN", Name = "Fan speed", Unit = "rpm" }
    ];

    public static DeviceType[] DeviceTypes =>
    [
        new() { Id = ServerDeviceTypeId, Name = "Rack server", Description = "Rack-mounted server with active cooling" },
        new() { Id = 2, Name = "Network switch", Description = "Managed network switch" }
    ];

    public static Company[] Companies =>
    [
        new() { Id = TestCompanyId, Name = "Test Company LLC", ContactEmail = "contact@test-company.example", ContactPhone = "+380000000000" }
    ];

    public static Device[] Devices =>
    [
        new()
        {
            Id = TestDeviceId,
            CompanyId = TestCompanyId,
            DeviceTypeId = ServerDeviceTypeId,
            SerialNumber = "SRV-0001",
            Name = "Test server",
            Location = "Server room 1",
            ConnectionStatus = ConnectionStatus.Unknown,
            TelemetryIntervalSec = 60,
            ApiKeyHash = ApiKeyHasher.Hash(TestDeviceApiKey),
            IsActive = true
        }
    ];

    public static MeasurementNode[] MeasurementNodes =>
    [
        new() { Id = 1, DeviceId = TestDeviceId, MetricId = TemperatureMetricId, Code = "T1" },
        new() { Id = 2, DeviceId = TestDeviceId, MetricId = VoltageMetricId, Code = "V1" },
        new() { Id = 3, DeviceId = TestDeviceId, MetricId = CurrentMetricId, Code = "I1" },
        new() { Id = 4, DeviceId = TestDeviceId, MetricId = FanSpeedMetricId, Code = "F1" }
    ];

    public static ThresholdRule[] ThresholdRules =>
    [
        new()
        {
            Id = 1,
            DeviceTypeId = ServerDeviceTypeId,
            MetricId = TemperatureMetricId,
            WarningValue = 70m,
            CriticalValue = 85m,
            DurationSec = 60,
            Hysteresis = 3m,
            IsEnabled = true
        }
    ];

    /// <summary>
    /// Тестові облікові записи для перевірки ролей у Swagger. Паролі зберігаються лише як хеші PBKDF2:
    /// керівник — <c>Manager#2026</c>, інженер — <c>Engineer#2026</c>, клієнт — <c>Client#2026</c>.
    /// </summary>
    public static User[] Users =>
    [
        new()
        {
            Id = 1,
            Email = "manager@healthgear.example",
            PasswordHash = "PBKDF2-SHA256$100000$aGctc2VlZC1tYW5hZ2VyIQ==$MFJnD4ceLQewFxcWKc/Q1u/1jPfLO72iAg0H7zkEZkU=",
            FullName = "Olena Manager",
            Type = UserType.Staff,
            Role = UserRole.Manager,
            TimeZone = "Europe/Kyiv",
            Language = "uk",
            UnitSystem = UnitSystem.Metric
        },
        new()
        {
            Id = 2,
            Email = "engineer@healthgear.example",
            PasswordHash = "PBKDF2-SHA256$100000$aGctc2VlZC1lbmdpbmVlcg==$WnrDdDNoIJ3NgsW/hTzpp1f/rsP75SITITLnzMuONKs=",
            FullName = "Ivan Engineer",
            Type = UserType.Staff,
            Role = UserRole.Engineer,
            TimeZone = "Europe/Kyiv",
            Language = "uk",
            UnitSystem = UnitSystem.Metric
        },
        new()
        {
            Id = 3,
            CompanyId = TestCompanyId,
            Email = "client@test-company.example",
            PasswordHash = "PBKDF2-SHA256$100000$aGctc2VlZC1jbGllbnQhIQ==$NwZJHtH98B1ker19k7Bq+oH2ait8WjfiwEsIIH3gEKo=",
            FullName = "John Client",
            Type = UserType.CompanyRepresentative,
            Role = UserRole.Client,
            TimeZone = "America/New_York",
            Language = "en",
            UnitSystem = UnitSystem.Imperial
        }
    ];
}
