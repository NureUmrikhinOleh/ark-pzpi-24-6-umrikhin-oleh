using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class SummaryReferenceConfiguration : IEntityTypeConfiguration<SummaryReference>
{
    public void Configure(EntityTypeBuilder<SummaryReference> builder)
    {
        builder.ToTable("SummaryReference");

        builder.HasOne(r => r.Summary)
            .WithMany(s => s.References)
            .HasForeignKey(r => r.SummaryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.DeviceEvent)
            .WithMany()
            .HasForeignKey(r => r.DeviceEventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
