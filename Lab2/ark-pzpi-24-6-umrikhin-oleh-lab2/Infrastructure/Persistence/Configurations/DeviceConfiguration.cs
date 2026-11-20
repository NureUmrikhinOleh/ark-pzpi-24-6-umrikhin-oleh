using HealthGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthGear.Infrastructure.Persistence.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Device");

        builder.Property(d => d.SerialNumber).HasMaxLength(64).IsRequired();
        builder.HasIndex(d => d.SerialNumber).IsUnique();

        // SHA-256 у шістнадцятковому вигляді займає 64 символи; запас — для зміни алгоритму.
        builder.Property(d => d.ApiKeyHash).HasMaxLength(128).IsRequired();
        builder.HasIndex(d => d.ApiKeyHash).IsUnique();

        builder.Property(d => d.Name).HasMaxLength(150).IsRequired();
        builder.Property(d => d.Location).HasMaxLength(200);

        builder.HasOne(d => d.Company)
            .WithMany(c => c.Devices)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.DeviceType)
            .WithMany(t => t.Devices)
            .HasForeignKey(d => d.DeviceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.Devices);
    }
}
