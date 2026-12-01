using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="VehicleAssignment"/>.</summary>
public class VehicleAssignmentConfiguration : BaseEntityConfiguration<VehicleAssignment>
{
    protected override void ConfigureEntity(EntityTypeBuilder<VehicleAssignment> builder)
    {
        builder.ToTable("VehicleAssignments", table => table.HasCheckConstraint(
            "CK_VehicleAssignments_Dates",
            "\"EndDateUtc\" IS NULL OR \"EndDateUtc\" >= \"StartDateUtc\""));

        builder.Property(a => a.StartDateUtc).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(a => a.EndDateUtc).HasColumnType("timestamp with time zone");
        builder.Property(a => a.Notes).HasMaxLength(500);

        // Dato derivado de EndDateUtc: no se almacena una bandera aparte.
        builder.Ignore(a => a.IsActive);

        builder.HasOne(a => a.Vehicle)
            .WithMany()
            .HasForeignKey(a => a.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Driver)
            .WithMany()
            .HasForeignKey(a => a.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índices únicos filtrados: la base de datos garantiza una sola asignación abierta
        // por unidad y una sola por conductor.
        builder.HasIndex(a => a.VehicleId)
            .IsUnique()
            .HasFilter("\"EndDateUtc\" IS NULL")
            .HasDatabaseName("UX_VehicleAssignments_OpenVehicle");

        builder.HasIndex(a => a.DriverId)
            .IsUnique()
            .HasFilter("\"EndDateUtc\" IS NULL")
            .HasDatabaseName("UX_VehicleAssignments_OpenDriver");

        builder.HasIndex(a => new { a.VehicleId, a.StartDateUtc })
            .HasDatabaseName("IX_VehicleAssignments_Vehicle_Start");

        builder.HasData(SeedData.VehicleAssignments);
    }
}
