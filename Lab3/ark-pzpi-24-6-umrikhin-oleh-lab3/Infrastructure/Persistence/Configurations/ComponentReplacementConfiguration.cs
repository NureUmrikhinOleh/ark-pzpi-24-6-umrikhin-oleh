using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class ComponentReplacementConfiguration : IEntityTypeConfiguration<ComponentReplacement>
{
    public void Configure(EntityTypeBuilder<ComponentReplacement> builder)
    {
        builder.ToTable("ComponentReplacement");

        builder.Property(r => r.Note).HasMaxLength(500);

        builder.HasOne(r => r.ServiceCase)
            .WithMany(c => c.ComponentReplacements)
            .HasForeignKey(r => r.ServiceCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.OldComponent)
            .WithMany()
            .HasForeignKey(r => r.OldComponentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.NewComponent)
            .WithMany()
            .HasForeignKey(r => r.NewComponentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
