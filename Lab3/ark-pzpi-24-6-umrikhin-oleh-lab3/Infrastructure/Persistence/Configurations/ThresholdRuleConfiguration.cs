using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class ThresholdRuleConfiguration : IEntityTypeConfiguration<ThresholdRule>
{
    public void Configure(EntityTypeBuilder<ThresholdRule> builder)
    {
        builder.ToTable("ThresholdRule");

        builder.HasIndex(r => new { r.DeviceTypeId, r.MetricId }).IsUnique();

        builder.HasOne(r => r.Metric)
            .WithMany(m => m.ThresholdRules)
            .HasForeignKey(r => r.MetricId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.DeviceType)
            .WithMany(t => t.ThresholdRules)
            .HasForeignKey(r => r.DeviceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.ThresholdRules);
    }
}
