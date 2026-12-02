using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class SystemSettingsConfiguration : IEntityTypeConfiguration<SystemSettings>
{
    public void Configure(EntityTypeBuilder<SystemSettings> builder)
    {
        builder.ToTable("SystemSettings");

        // Ідентифікатор фіксований: таблиця зберігає один рядок налаштувань.
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.HasData(new SystemSettings
        {
            Id = SystemSettings.SingletonId,
            AutoCreateServiceCases = true,
            OfflineAfterMissedIntervals = 3,
            MeasurementRetentionDays = 365,
            UpdatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
