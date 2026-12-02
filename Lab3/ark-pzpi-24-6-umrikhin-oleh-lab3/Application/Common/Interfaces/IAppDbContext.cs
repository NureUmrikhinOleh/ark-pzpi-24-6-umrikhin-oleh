using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Application.Common.Interfaces;

/// <summary>
/// Абстракція контексту бази даних для сервісів шару Application.
/// Дає змогу сервісам працювати з даними, не залежачи від шару Infrastructure.
/// </summary>
public interface IAppDbContext
{
    DbSet<Company> Companies { get; }

    DbSet<User> Users { get; }

    DbSet<DeviceType> DeviceTypes { get; }

    DbSet<Metric> Metrics { get; }

    DbSet<ThresholdRule> ThresholdRules { get; }

    DbSet<Device> Devices { get; }

    DbSet<MeasurementNode> MeasurementNodes { get; }

    DbSet<Measurement> Measurements { get; }

    DbSet<ModeInterval> ModeIntervals { get; }

    DbSet<DeviceEvent> DeviceEvents { get; }

    DbSet<Component> Components { get; }

    DbSet<ComponentReplacement> ComponentReplacements { get; }

    DbSet<ServiceCase> ServiceCases { get; }

    DbSet<DiagnosticSummary> DiagnosticSummaries { get; }

    DbSet<SummaryReference> SummaryReferences { get; }

    DbSet<SystemSettings> SystemSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
