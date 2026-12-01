using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="ExchangeRate"/>.</summary>
public class ExchangeRateConfiguration : BaseEntityConfiguration<ExchangeRate>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.ToTable("ExchangeRates", table => table.HasCheckConstraint("CK_ExchangeRates_BsPerUsd", "\"BsPerUsd\" > 0"));

        builder.Property(r => r.Date).HasColumnType("date").IsRequired();

        // Cuatro decimales para no truncar la tasa Bs/USD.
        builder.Property(r => r.BsPerUsd).HasPrecision(18, 4).IsRequired();
        builder.Property(r => r.Source).HasMaxLength(50).IsRequired();

        // Una sola tasa oficial por día.
        builder.HasIndex(r => r.Date).IsUnique().HasDatabaseName("UX_ExchangeRates_Date");

        builder.HasData(SeedData.ExchangeRates);
    }
}
