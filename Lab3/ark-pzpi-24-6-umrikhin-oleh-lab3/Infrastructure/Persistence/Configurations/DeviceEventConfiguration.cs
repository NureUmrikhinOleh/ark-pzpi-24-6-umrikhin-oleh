using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class DeviceEventConfiguration : IEntityTypeConfiguration<DeviceEvent>
{
    public void Configure(EntityTypeBuilder<DeviceEvent> builder)
    {
        builder.ToTable("DeviceEvent");

        builder.HasIndex(e => new { e.DeviceId, e.StartedAt });

        builder.HasOne(e => e.Device)
            .WithMany(d => d.Events)
            .HasForeignKey(e => e.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Rule)
            .WithMany(r => r.DeviceEvents)
            .HasForeignKey(e => e.RuleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.ServiceCase)
            .WithMany(c => c.Events)
            .HasForeignKey(e => e.ServiceCaseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
