using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="Vehicle"/>.</summary>
public class VehicleConfiguration : BaseEntityConfiguration<Vehicle>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles", table => table.HasCheckConstraint("CK_Vehicles_Year", "\"Year\" BETWEEN 1950 AND 2100"));

        builder.Property(v => v.ControlNumber).HasMaxLength(20).IsRequired();
        builder.Property(v => v.Plate).HasMaxLength(10).IsRequired();
        builder.Property(v => v.Brand).HasMaxLength(50).IsRequired();
        builder.Property(v => v.Model).HasMaxLength(50).IsRequired();
        builder.Property(v => v.Color).HasMaxLength(30).IsRequired();
        builder.Property(v => v.BodySerial).HasMaxLength(30).IsRequired();
        builder.Property(v => v.EngineSerial).HasMaxLength(30).IsRequired();
        builder.Property(v => v.OperationalStatus).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(v => v.StatusReason).HasMaxLength(300);
        builder.Property(v => v.InsuranceExpiry).IsRequired();

        // Concurrencia optimista: xmin es una columna de sistema de PostgreSQL, por lo que no ocupa espacio
        // adicional. EF añade "AND xmin = @version" a cada UPDATE y detecta si otra operación modificó la fila.
        builder.Property(v => v.Version)
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        // Relación N:1 con el propietario. Restrict impide borrar un socio que tenga unidades.
        builder.HasOne(v => v.Owner)
            .WithMany()
            .HasForeignKey(v => v.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Claves naturales con índice único.
        builder.HasIndex(v => v.ControlNumber).IsUnique().HasDatabaseName("UX_Vehicles_ControlNumber");
        builder.HasIndex(v => v.Plate).IsUnique().HasDatabaseName("UX_Vehicles_Plate");
        builder.HasIndex(v => v.BodySerial).IsUnique().HasDatabaseName("UX_Vehicles_BodySerial");
        builder.HasIndex(v => v.EngineSerial).IsUnique().HasDatabaseName("UX_Vehicles_EngineSerial");

        // Índices de apoyo para los filtros y reportes más frecuentes.
        builder.HasIndex(v => v.OperationalStatus).HasDatabaseName("IX_Vehicles_OperationalStatus");
        builder.HasIndex(v => v.OwnerId).HasDatabaseName("IX_Vehicles_OwnerId");
        builder.HasIndex(v => v.InsuranceExpiry).HasDatabaseName("IX_Vehicles_InsuranceExpiry");

        builder.HasData(SeedData.Vehicles);
    }
}
