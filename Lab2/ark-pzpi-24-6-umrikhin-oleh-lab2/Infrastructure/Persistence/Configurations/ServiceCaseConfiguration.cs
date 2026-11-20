using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class ServiceCaseConfiguration : IEntityTypeConfiguration<ServiceCase>
{
    public void Configure(EntityTypeBuilder<ServiceCase> builder)
    {
        builder.ToTable("ServiceCase");

        builder.Property(c => c.Title).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Verdict).HasMaxLength(1000);

        // Черга ремонтів зазвичай фільтрується за статусом.
        builder.HasIndex(c => c.Status);

        builder.HasOne(c => c.Device)
            .WithMany(d => d.ServiceCases)
            .HasForeignKey(c => c.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.AssignedEngineer)
            .WithMany(u => u.AssignedServiceCases)
            .HasForeignKey(c => c.AssignedEngineerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
