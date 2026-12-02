using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class DiagnosticSummaryConfiguration : IEntityTypeConfiguration<DiagnosticSummary>
{
    public void Configure(EntityTypeBuilder<DiagnosticSummary> builder)
    {
        builder.ToTable("DiagnosticSummary");

        builder.Property(s => s.SummaryText).IsRequired();
        builder.Property(s => s.GeneratedBy).HasMaxLength(100).IsRequired().HasDefaultValue("rule-based");

        builder.HasOne(s => s.ServiceCase)
            .WithMany(c => c.DiagnosticSummaries)
            .HasForeignKey(s => s.ServiceCaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
