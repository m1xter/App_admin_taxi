using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Infrastructure.Persistence.Seed;

namespace TaxiAdmin.Infrastructure.Persistence.Configurations;

public class TaxiConfiguration : IEntityTypeConfiguration<Taxi>
{
    public void Configure(EntityTypeBuilder<Taxi> builder)
    {
        builder.ToTable("taxis", table =>
        {
            table.HasCheckConstraint("ck_taxis_year", "year BETWEEN 1990 AND 2100");
            table.HasCheckConstraint("ck_taxis_status", "status IN ('Available', 'Busy', 'Offline')");
        });

        builder.HasKey(t => t.Id).HasName("pk_taxis");

        builder.Property(t => t.Id)
            .HasColumnName("id");

        builder.Property(t => t.Plate)
            .HasColumnName("plate")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(t => t.Brand)
            .HasColumnName("brand")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Model)
            .HasColumnName("model")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Year)
            .HasColumnName("year")
            .IsRequired();

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        builder.Property(t => t.DriverId)
            .HasColumnName("driver_id");

        builder.HasOne(t => t.Driver)
            .WithMany(d => d.Taxis)
            .HasForeignKey(t => t.DriverId)
            .HasConstraintName("fk_taxis_drivers_driver_id")
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(t => t.Plate)
            .IsUnique()
            .HasDatabaseName("ux_taxis_plate");

        builder.HasIndex(t => t.Status)
            .HasDatabaseName("ix_taxis_status");

        builder.HasIndex(t => t.DriverId)
            .HasDatabaseName("ix_taxis_driver_id");

        builder.HasData(SeedData.Taxis);
    }
}
