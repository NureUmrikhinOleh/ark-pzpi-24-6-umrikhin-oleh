using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using HealthGear.Domain.Enums;
using HealthGear.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Infrastructure.Persistence;

/// <summary>
/// Контекст бази даних MS SQL Server програмної системи.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    private const int DefaultEnumLength = 20;
    private const int EventTypeLength = 30;
    private const int UserTypeLength = 30;

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<User> Users => Set<User>();

    public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();

    public DbSet<Metric> Metrics => Set<Metric>();

    public DbSet<ThresholdRule> ThresholdRules => Set<ThresholdRule>();

    public DbSet<Device> Devices => Set<Device>();

    public DbSet<MeasurementNode> MeasurementNodes => Set<MeasurementNode>();

    public DbSet<Measurement> Measurements => Set<Measurement>();

    public DbSet<ModeInterval> ModeIntervals => Set<ModeInterval>();

    public DbSet<DeviceEvent> DeviceEvents => Set<DeviceEvent>();

    public DbSet<Component> Components => Set<Component>();

    public DbSet<ComponentReplacement> ComponentReplacements => Set<ComponentReplacement>();

    public DbSet<ServiceCase> ServiceCases => Set<ServiceCase>();

    public DbSet<DiagnosticSummary> DiagnosticSummaries => Set<DiagnosticSummary>();

    public DbSet<SummaryReference> SummaryReferences => Set<SummaryReference>();

    public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Застосовує всі класи IEntityTypeConfiguration з цієї збірки.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <summary>
    /// Спільні правила відображення типів, щоб не повторювати їх у кожній конфігурації.
    /// </summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Значення вимірювань і порогів: 8 цифр до коми та 4 після.
        configurationBuilder.Properties<decimal>().HavePrecision(12, 4);

        configurationBuilder.Properties<DateTime>()
            .HaveColumnType("datetime2")
            .HaveConversion<UtcDateTimeConverter>();

        // Перелічення зберігаються рядками: дані читабельні, а зміна порядку значень не псує БД.
        configurationBuilder.Properties<UserRole>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<UserType>().HaveConversion<string>().HaveMaxLength(UserTypeLength);
        configurationBuilder.Properties<UnitSystem>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<ConnectionStatus>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<DeviceEventType>().HaveConversion<string>().HaveMaxLength(EventTypeLength);
        configurationBuilder.Properties<EventSeverity>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<OperatingMode>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<ServiceCaseStatus>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<ServiceCasePriority>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
        configurationBuilder.Properties<ServiceCaseSource>().HaveConversion<string>().HaveMaxLength(DefaultEnumLength);
    }
}
