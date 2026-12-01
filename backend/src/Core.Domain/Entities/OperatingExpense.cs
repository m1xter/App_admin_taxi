using Core.Domain.Common;
using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

/// <summary>
/// Egreso operativo de la línea, clasificado en una categoría fija. Una vez registrado,
/// su monto, tasa y moneda no se editan: la corrección se hace anulándolo y creando uno nuevo.
/// </summary>
public class OperatingExpense : BaseEntity
{
    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar Register.
    private OperatingExpense()
    {
    }

    /// <summary>Número de comprobante. Es único.</summary>
    public string VoucherNumber { get; private set; } = string.Empty;

    /// <summary>Categoría del gasto.</summary>
    public ExpenseCategory Category { get; private set; }

    /// <summary>Fecha y hora del gasto en UTC.</summary>
    public DateTime ExpenseDateUtc { get; private set; }

    /// <summary>Descripción del gasto.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Método de pago utilizado.</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Moneda en la que se realizó el gasto.</summary>
    public Currency Currency { get; private set; }

    /// <summary>Monto original en la moneda del gasto.</summary>
    public decimal OriginalAmount { get; private set; }

    /// <summary>Tasa de cambio enlazada; nula si el gasto fue en USD.</summary>
    public Guid? ExchangeRateId { get; private set; }

    /// <summary>Tasa de cambio enlazada.</summary>
    public ExchangeRate? ExchangeRate { get; private set; }

    /// <summary>Copia inmutable de la tasa aplicada (1 si el gasto fue en USD).</summary>
    public decimal AppliedRate { get; private set; }

    /// <summary>Equivalente en USD, calculado por el sistema.</summary>
    public decimal UsdEquivalentAmount { get; private set; }

    /// <summary>Número de factura o referencia bancaria que respalda el gasto.</summary>
    public string SupportReference { get; private set; } = string.Empty;

    /// <summary>Estado del gasto.</summary>
    public ExpenseStatus Status { get; private set; } = ExpenseStatus.Registered;

    /// <summary>Motivo de anulación.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Registra un gasto calculando su equivalente en USD con la tasa vigente.</summary>
    /// <exception cref="ArgumentException">Si faltan datos obligatorios o el monto no es válido.</exception>
    /// <exception cref="InvalidOperationException">Si el gasto es en VES y no hay tasa del día.</exception>
    public static OperatingExpense Register(
        string voucherNumber,
        ExpenseCategory category,
        string description,
        PaymentMethod paymentMethod,
        Currency currency,
        decimal originalAmount,
        string supportReference,
        ExchangeRate? currentRate,
        DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(voucherNumber))
        {
            throw new ArgumentException("El número de comprobante es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("La descripción es obligatoria.");
        }

        var conversion = CurrencyConversion.Calculate(currency, originalAmount, currentRate, nowUtc);

        return new OperatingExpense
        {
            VoucherNumber = voucherNumber.Trim(),
            Category = category,
            ExpenseDateUtc = nowUtc,
            Description = description.Trim(),
            PaymentMethod = paymentMethod,
            Currency = currency,
            OriginalAmount = originalAmount,
            ExchangeRateId = conversion.ExchangeRateId,
            ExchangeRate = conversion.ExchangeRateId is null ? null : currentRate,
            AppliedRate = conversion.AppliedRate,
            UsdEquivalentAmount = conversion.UsdEquivalentAmount,
            SupportReference = supportReference.Trim()
        };
    }

    /// <summary>Anula el gasto con un motivo.</summary>
    /// <exception cref="InvalidOperationException">Si el gasto ya estaba anulado.</exception>
    /// <exception cref="ArgumentException">Si falta el motivo.</exception>
    public void Cancel(string reason)
    {
        if (Status == ExpenseStatus.Cancelled)
        {
            throw new InvalidOperationException("El gasto ya está anulado.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("El motivo de anulación es obligatorio.");
        }

        CancellationReason = reason.Trim();
        Status = ExpenseStatus.Cancelled;
    }
}
