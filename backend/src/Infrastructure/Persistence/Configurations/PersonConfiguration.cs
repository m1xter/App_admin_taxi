using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="Person"/>.</summary>
public class PersonConfiguration : BaseEntityConfiguration<Person>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Person> builder)
    {
        // La base de datos también garantiza que quien conduce tenga licencia y certificado médico.
        builder.ToTable("People", table => table.HasCheckConstraint(
            "CK_People_DriverData",
            "\"Role\" = 'Partner' OR (\"LicenseNumber\" IS NOT NULL AND \"LicenseGrade\" IS NOT NULL " +
            "AND \"LicenseExpiry\" IS NOT NULL AND \"MedicalCertificateExpiry\" IS NOT NULL)"));

        builder.Property(p => p.IdNumber).HasMaxLength(20).IsRequired();
        builder.Property(p => p.FullName).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Phone).HasMaxLength(25).IsRequired();

        // Las enumeraciones se guardan como texto para que los datos sean legibles.
        builder.Property(p => p.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.PhotoUrl).HasMaxLength(500);
        builder.Property(p => p.LicenseNumber).HasMaxLength(30);
        builder.Property(p => p.LicenseGrade).HasMaxLength(10);

        // Propiedades derivadas: no se persisten.
        builder.Ignore(p => p.IsDriver);
        builder.Ignore(p => p.IsPartner);

        builder.HasIndex(p => p.IdNumber).IsUnique().HasDatabaseName("UX_People_IdNumber");
        builder.HasIndex(p => p.Role).HasDatabaseName("IX_People_Role");

        builder.HasData(SeedData.People);
    }
}
