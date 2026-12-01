using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Infrastructure.Persistence.Seed;

namespace TaxiAdmin.Infrastructure.Persistence.Configurations;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("drivers");

        builder.HasKey(d => d.Id).HasName("pk_drivers");

        builder.Property(d => d.Id)
            .HasColumnName("id");

        builder.Property(d => d.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(d => d.LicenseNumber)
            .HasColumnName("license_number")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(d => d.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(d => d.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(d => d.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        builder.HasIndex(d => d.LicenseNumber)
            .IsUnique()
            .HasDatabaseName("ux_drivers_license_number");

        builder.HasIndex(d => d.IsActive)
            .HasDatabaseName("ix_drivers_is_active");

        builder.HasData(SeedData.Drivers);
    }
}
