using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class MeasurementConfiguration : IEntityTypeConfiguration<Measurement>
{
    public void Configure(EntityTypeBuilder<Measurement> builder)
    {
        builder.ToTable("Measurement");

        // Складений індекс для вибірки часового ряду вузла за інтервалом часу.
        builder.HasIndex(m => new { m.NodeId, m.MeasuredAt });

        builder.HasOne(m => m.Node)
            .WithMany(n => n.Measurements)
            .HasForeignKey(m => m.NodeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
