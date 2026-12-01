using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="Fee"/>.</summary>
public class FeeConfiguration : BaseEntityConfiguration<Fee>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Fee> builder)
    {
        builder.ToTable("Fees", table =>
        {
            table.HasCheckConstraint("CK_Fees_ExpectedAmount", "\"ExpectedAmountUsd\" > 0");
            table.HasCheckConstraint("CK_Fees_Period", "\"Period\" ~ '^[0-9]{4}-(0[1-9]|1[0-2])$'");

            // Los cobros eventuales exigen motivo; la cuota de puesto no.
            table.HasCheckConstraint("CK_Fees_OneOffReason", "\"Concept\" = 'SeatFee' OR \"Reason\" IS NOT NULL");
            table.HasCheckConstraint("CK_Fees_DueDate", "\"DueDate\" >= \"OriginalDueDate\"");
        });

        builder.Property(f => f.Concept).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(f => f.Reason).HasMaxLength(300);
        builder.Property(f => f.Period).HasMaxLength(7).IsRequired();

        // Montos en NUMERIC(18,2) y tasas en NUMERIC(18,4).
        builder.Property(f => f.ExpectedAmountUsd).HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.DueDate).IsRequired();
        builder.Property(f => f.OriginalDueDate).IsRequired();
        builder.Property(f => f.LastExtensionReason).HasMaxLength(300);
        builder.Property(f => f.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Datos del pago: solo se llenan cuando la cuota se cobra.
        builder.Property(f => f.PaidAtUtc).HasColumnType("timestamp with time zone");
        builder.Property(f => f.PaymentCurrency).HasConversion<string>().HasMaxLength(5);
        builder.Property(f => f.AmountPaid).HasPrecision(18, 2);
        builder.Property(f => f.AppliedRate).HasPrecision(18, 4);
        builder.Property(f => f.UsdEquivalentAmount).HasPrecision(18, 2);
        builder.Property(f => f.PaymentMethod).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.PaymentReference).HasMaxLength(100);
        builder.Property(f => f.ReceiptNumber).HasMaxLength(30);

        builder.Property(f => f.CancellationReason).HasMaxLength(300);
        builder.Property(f => f.CancelledAtUtc).HasColumnType("timestamp with time zone");

        // Todas las claves foráneas usan Restrict: nada se borra en cascada.
        builder.HasOne(f => f.Vehicle)
            .WithMany()
            .HasForeignKey(f => f.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Responsible)
            .WithMany()
            .HasForeignKey(f => f.ResponsibleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.ExchangeRate)
            .WithMany()
            .HasForeignKey(f => f.ExchangeRateId)
            .OnDelete(DeleteBehavior.Restrict);

        // El número de recibo es único, pero solo entre las cuotas que ya tienen recibo.
        builder.HasIndex(f => f.ReceiptNumber)
            .IsUnique()
            .HasFilter("\"ReceiptNumber\" IS NOT NULL")
            .HasDatabaseName("UX_Fees_ReceiptNumber");

        // Una sola cuota de puesto por unidad y mes; los cobros eventuales pueden repetirse.
        builder.HasIndex(f => new { f.VehicleId, f.Period })
            .IsUnique()
            .HasFilter("\"Concept\" = 'SeatFee'")
            .HasDatabaseName("UX_Fees_SeatFee_Vehicle_Period");

        // Índices de apoyo para morosidad y estados de cuenta.
        builder.HasIndex(f => new { f.Status, f.DueDate }).HasDatabaseName("IX_Fees_Status_DueDate");
        builder.HasIndex(f => new { f.VehicleId, f.Status }).HasDatabaseName("IX_Fees_Vehicle_Status");
        builder.HasIndex(f => f.ResponsibleId).HasDatabaseName("IX_Fees_ResponsibleId");
        builder.HasIndex(f => f.ExchangeRateId).HasDatabaseName("IX_Fees_ExchangeRateId");

        builder.HasData(SeedData.Fees);
    }
}
