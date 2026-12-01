using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Infrastructure.Persistence.Seed;

namespace TaxiAdmin.Infrastructure.Persistence.Configurations;

public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("trips", table =>
        {
            table.HasCheckConstraint("ck_trips_fare", "fare >= 0");
            table.HasCheckConstraint("ck_trips_distance_km", "distance_km >= 0");
            table.HasCheckConstraint("ck_trips_status", "status IN ('Requested', 'InProgress', 'Completed', 'Cancelled')");
            table.HasCheckConstraint("ck_trips_completed_at", "completed_at IS NULL OR completed_at >= requested_at");
        });

        builder.HasKey(t => t.Id).HasName("pk_trips");

        builder.Property(t => t.Id)
            .HasColumnName("id");

        builder.Property(t => t.Origin)
            .HasColumnName("origin")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.Destination)
            .HasColumnName("destination")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.DistanceKm)
            .HasColumnName("distance_km")
            .HasPrecision(8, 2);

        builder.Property(t => t.Fare)
            .HasColumnName("fare")
            .HasPrecision(12, 2);

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.RequestedAt)
            .HasColumnName("requested_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(t => t.CompletedAt)
            .HasColumnName("completed_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(t => t.TaxiId)
            .HasColumnName("taxi_id");

        builder.Property(t => t.DriverId)
            .HasColumnName("driver_id");

        builder.HasOne(t => t.Taxi)
            .WithMany(taxi => taxi.Trips)
            .HasForeignKey(t => t.TaxiId)
            .HasConstraintName("fk_trips_taxis_taxi_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Driver)
            .WithMany(d => d.Trips)
            .HasForeignKey(t => t.DriverId)
            .HasConstraintName("fk_trips_drivers_driver_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.TaxiId, t.RequestedAt })
            .HasDatabaseName("ix_trips_taxi_id_requested_at");

        builder.HasIndex(t => new { t.DriverId, t.Status })
            .HasDatabaseName("ix_trips_driver_id_status");

        builder.HasIndex(t => new { t.Status, t.RequestedAt })
            .HasDatabaseName("ix_trips_status_requested_at");

        builder.HasData(SeedData.Trips);
    }
}
