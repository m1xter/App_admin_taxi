using Core.Domain.Entities;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>Mapeo con Fluent API de <see cref="OperatingExpense"/>.</summary>
public class OperatingExpenseConfiguration : BaseEntityConfiguration<OperatingExpense>
{
    protected override void ConfigureEntity(EntityTypeBuilder<OperatingExpense> builder)
    {
        builder.ToTable("OperatingExpenses", table =>
        {
            table.HasCheckConstraint("CK_OperatingExpenses_Amount", "\"OriginalAmount\" > 0");
            table.HasCheckConstraint("CK_OperatingExpenses_Rate", "\"AppliedRate\" > 0");
        });

        builder.Property(e => e.VoucherNumber).HasMaxLength(30).IsRequired();
        builder.Property(e => e.Category).HasConversion<string>().HasMaxLength(40).IsRequired();
        builder.Property(e => e.ExpenseDateUtc).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(e => e.Description).HasMaxLength(200).IsRequired();
        builder.Property(e => e.PaymentMethod).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.Currency).HasConversion<string>().HasMaxLength(5).IsRequired();

        // Montos en NUMERIC(18,2) y tasa en NUMERIC(18,4).
        builder.Property(e => e.OriginalAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.AppliedRate).HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.UsdEquivalentAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.SupportReference).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.CancellationReason).HasMaxLength(300);

        builder.HasOne(e => e.ExchangeRate)
            .WithMany()
            .HasForeignKey(e => e.ExchangeRateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.VoucherNumber).IsUnique().HasDatabaseName("UX_OperatingExpenses_VoucherNumber");

        // Índices de apoyo para el balance financiero y el desglose por categoría.
        builder.HasIndex(e => new { e.Status, e.ExpenseDateUtc }).HasDatabaseName("IX_OperatingExpenses_Status_Date");
        builder.HasIndex(e => new { e.Category, e.ExpenseDateUtc }).HasDatabaseName("IX_OperatingExpenses_Category_Date");
        builder.HasIndex(e => e.ExchangeRateId).HasDatabaseName("IX_OperatingExpenses_ExchangeRateId");

        builder.HasData(SeedData.OperatingExpenses);
    }
}
