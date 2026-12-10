using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class ModeIntervalConfiguration : IEntityTypeConfiguration<ModeInterval>
{
    public void Configure(EntityTypeBuilder<ModeInterval> builder)
    {
        builder.ToTable("ModeInterval");

        builder.HasIndex(i => new { i.DeviceId, i.StartedAt });

        builder.HasOne(i => i.Device)
            .WithMany(d => d.ModeIntervals)
            .HasForeignKey(i => i.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
