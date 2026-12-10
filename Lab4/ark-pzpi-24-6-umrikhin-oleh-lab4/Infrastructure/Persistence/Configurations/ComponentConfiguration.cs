using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.ToTable("Component");

        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.ComponentType).HasMaxLength(50).IsRequired();
        builder.Property(c => c.SerialNumber).HasMaxLength(64);

        builder.HasOne(c => c.Device)
            .WithMany(d => d.Components)
            .HasForeignKey(c => c.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
