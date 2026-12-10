using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class MeasurementNodeConfiguration : IEntityTypeConfiguration<MeasurementNode>
{
    public void Configure(EntityTypeBuilder<MeasurementNode> builder)
    {
        builder.ToTable("MeasurementNode");

        builder.Property(n => n.Code).HasMaxLength(30).IsRequired();

        builder.HasIndex(n => new { n.DeviceId, n.Code }).IsUnique();

        builder.HasOne(n => n.Device)
            .WithMany(d => d.MeasurementNodes)
            .HasForeignKey(n => n.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Metric)
            .WithMany(m => m.MeasurementNodes)
            .HasForeignKey(n => n.MetricId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.MeasurementNodes);
    }
}
