using Core.Domain.Common;
using Core.Domain.Enums;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

/// <summary>
/// Obligación de pago de una unidad: la cuota mensual de puesto o un cobro eventual
/// (ayuda solidaria o cuota extraordinaria). Concentra las reglas de pago, prórroga y anulación.
/// </summary>
public class Fee : BaseEntity
{
    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar las fábricas Create*.
    private Fee()
    {
    }

    /// <summary>Identificador de la unidad a la que aplica la cuota.</summary>
    public Guid VehicleId { get; private set; }

    /// <summary>Unidad a la que aplica la cuota.</summary>
    public Vehicle Vehicle { get; private set; } = null!;

    /// <summary>Identificador de la persona responsable del pago.</summary>
    public Guid ResponsibleId { get; private set; }

    /// <summary>Persona responsable del pago.</summary>
    public Person Responsible { get; private set; } = null!;

    /// <summary>Concepto de la cuota.</summary>
    public FeeConcept Concept { get; private set; }

    /// <summary>Motivo del cobro. Es obligatorio en los cobros eventuales.</summary>
    public string? Reason { get; private set; }

    /// <summary>Período al que corresponde, en formato año-mes (yyyy-MM).</summary>
    public string Period { get; private set; } = string.Empty;

    /// <summary>Monto esperado en USD.</summary>
    public decimal ExpectedAmountUsd { get; private set; }

    /// <summary>Fecha límite vigente de pago.</summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>Fecha límite original. Nunca cambia, aunque se conceda una prórroga.</summary>
    public DateOnly OriginalDueDate { get; private set; }

    /// <summary>Cantidad de prórrogas concedidas.</summary>
    public int ExtensionCount { get; private set; }

    /// <summary>Motivo de la última prórroga concedida.</summary>
    public string? LastExtensionReason { get; private set; }

    /// <summary>Estado actual de la cuota.</summary>
    public FeeStatus Status { get; private set; } = FeeStatus.Pending;

    /// <summary>Fecha y hora del pago en UTC.</summary>
    public DateTime? PaidAtUtc { get; private set; }

    /// <summary>Moneda en la que se pagó.</summary>
    public Currency? PaymentCurrency { get; private set; }

    /// <summary>Monto recibido en la moneda del pago.</summary>
    public decimal? AmountPaid { get; private set; }

    /// <summary>Tasa de cambio enlazada al pago; nula si se pagó en USD.</summary>
    public Guid? ExchangeRateId { get; private set; }

    /// <summary>Tasa de cambio enlazada al pago.</summary>
    public ExchangeRate? ExchangeRate { get; private set; }

    /// <summary>Copia inmutable de la tasa aplicada al pagar.</summary>
    public decimal? AppliedRate { get; private set; }

    /// <summary>Equivalente en USD del pago, calculado por el sistema.</summary>
    public decimal? UsdEquivalentAmount { get; private set; }

    /// <summary>Método de pago utilizado.</summary>
    public PaymentMethod? PaymentMethod { get; private set; }

    /// <summary>Referencia bancaria o comprobante del pago.</summary>
    public string? PaymentReference { get; private set; }

    /// <summary>Número correlativo único del recibo emitido.</summary>
    public string? ReceiptNumber { get; private set; }

    /// <summary>Motivo de anulación.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Fecha y hora de anulación en UTC.</summary>
    public DateTime? CancelledAtUtc { get; private set; }

    /// <summary>Crea la cuota mensual de puesto de una unidad.</summary>
    /// <exception cref="ArgumentException">Si el monto o la fecha límite no son válidos.</exception>
    public static Fee CreateSeatFee(
        Vehicle vehicle,
        Person responsible,
        string period,
        decimal expectedAmountUsd,
        DateOnly dueDate,
        DateTime nowUtc) =>
        Create(vehicle, responsible, FeeConcept.SeatFee, null, period, expectedAmountUsd, dueDate, nowUtc);

    /// <summary>Crea un cobro eventual (ayuda solidaria o cuota extraordinaria), que exige un motivo.</summary>
    /// <exception cref="ArgumentException">Si el concepto es cuota de puesto, falta el motivo o los datos no son válidos.</exception>
    public static Fee CreateOneOffCharge(
        Vehicle vehicle,
        Person responsible,
        FeeConcept concept,
        string reason,
        decimal expectedAmountUsd,
        DateOnly dueDate,
        DateTime nowUtc)
    {
        if (concept == FeeConcept.SeatFee)
        {
            throw new ArgumentException("Un cobro eventual no puede tener el concepto de cuota de puesto.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("El motivo es obligatorio en los cobros eventuales.");
        }

        // Los cobros eventuales pertenecen al mes en que se generan.
        var period = $"{VenezuelaDate.Today(nowUtc):yyyy-MM}";
        return Create(vehicle, responsible, concept, reason.Trim(), period, expectedAmountUsd, dueDate, nowUtc);
    }

    /// <summary>
    /// Persiste el envejecimiento: marca la cuota como vencida si estaba pendiente y ya superó su fecha límite.
    /// Las lecturas (listados y conteo de morosidad) no dependen de este método: derivan el vencimiento
    /// con la fecha local de Venezuela. Queda disponible para un proceso o para flujos que sí quieran persistirlo.
    /// </summary>
    public void MarkOverdueIfDue(DateOnly today)
    {
        if (Status == FeeStatus.Pending && today > DueDate)
        {
            Status = FeeStatus.Overdue;
        }
    }

    /// <summary>
    /// Concede una prórroga a un cobro eventual pendiente o vencido. La fecha original se conserva
    /// y la cuota vuelve a Pendiente, por lo que deja de contar en la morosidad.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la cuota es de puesto o no está pendiente ni vencida.</exception>
    /// <exception cref="ArgumentException">Si falta el motivo o la nueva fecha no es posterior.</exception>
    public void Extend(DateOnly newDueDate, string reason, DateOnly today)
    {
        // La fecha de la cuota de puesto es fija: así se mide la morosidad real.
        if (Concept == FeeConcept.SeatFee)
        {
            throw new InvalidOperationException("La cuota de puesto no admite prórrogas.");
        }

        if (Status is not (FeeStatus.Pending or FeeStatus.Overdue))
        {
            throw new InvalidOperationException("Solo se pueden prorrogar cobros pendientes o vencidos.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("El motivo de la prórroga es obligatorio.");
        }

        if (newDueDate <= DueDate || newDueDate <= today)
        {
            throw new ArgumentException("La nueva fecha debe ser posterior a la fecha límite actual y a hoy.");
        }

        DueDate = newDueDate;
        ExtensionCount++;
        LastExtensionReason = reason.Trim();
        Status = FeeStatus.Pending;
    }

    /// <summary>
    /// Registra el pago íntegro de la cuota. El sistema calcula el equivalente en USD con la tasa vigente
    /// y guarda una copia de la tasa aplicada. No se admiten pagos parciales.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la cuota ya está pagada o anulada, falta la tasa del día o el pago no cubre el monto.</exception>
    /// <exception cref="ArgumentException">Si el monto o el número de recibo no son válidos.</exception>
    public void RegisterPayment(
        Currency currency,
        decimal amount,
        PaymentMethod paymentMethod,
        string reference,
        ExchangeRate? currentRate,
        string receiptNumber,
        DateTime nowUtc)
    {
        if (Status == FeeStatus.Paid)
        {
            throw new InvalidOperationException("La cuota ya fue pagada.");
        }

        if (Status == FeeStatus.Cancelled)
        {
            throw new InvalidOperationException("La cuota está anulada y no puede pagarse.");
        }

        if (string.IsNullOrWhiteSpace(receiptNumber))
        {
            throw new ArgumentException("El número de recibo es obligatorio.");
        }

        var conversion = CurrencyConversion.Calculate(currency, amount, currentRate, nowUtc);

        // El pago debe cubrir la cuota completa; quien no tiene el monto total elige otras cuotas.
        if (conversion.UsdEquivalentAmount < ExpectedAmountUsd)
        {
            throw new InvalidOperationException(
                $"No se admiten pagos parciales: el equivalente ({conversion.UsdEquivalentAmount:0.00} USD) no cubre el monto esperado ({ExpectedAmountUsd:0.00} USD).");
        }

        PaidAtUtc = nowUtc;
        PaymentCurrency = currency;
        AmountPaid = amount;
        ExchangeRateId = conversion.ExchangeRateId;
        ExchangeRate = conversion.ExchangeRateId is null ? null : currentRate;
        AppliedRate = conversion.AppliedRate;
        UsdEquivalentAmount = conversion.UsdEquivalentAmount;
        PaymentMethod = paymentMethod;
        PaymentReference = reference;
        ReceiptNumber = receiptNumber;
        Status = FeeStatus.Paid;
    }

    /// <summary>Anula la cuota con un motivo. Es un estado terminal y el número de recibo no se reutiliza.</summary>
    /// <exception cref="InvalidOperationException">Si la cuota ya estaba anulada.</exception>
    /// <exception cref="ArgumentException">Si falta el motivo.</exception>
    public void Cancel(string reason, DateTime nowUtc)
    {
        if (Status == FeeStatus.Cancelled)
        {
            throw new InvalidOperationException("La cuota ya está anulada.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("El motivo de anulación es obligatorio.");
        }

        CancellationReason = reason.Trim();
        CancelledAtUtc = nowUtc;
        Status = FeeStatus.Cancelled;
    }

    private static Fee Create(
        Vehicle vehicle,
        Person responsible,
        FeeConcept concept,
        string? reason,
        string period,
        decimal expectedAmountUsd,
        DateOnly dueDate,
        DateTime nowUtc)
    {
        if (expectedAmountUsd <= 0)
        {
            throw new ArgumentException("El monto esperado debe ser mayor que 0.");
        }

        if (dueDate < VenezuelaDate.Today(nowUtc))
        {
            throw new ArgumentException("La fecha límite no puede ser anterior al día de generación.");
        }

        return new Fee
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            ResponsibleId = responsible.Id,
            Responsible = responsible,
            Concept = concept,
            Reason = reason,
            Period = period,
            ExpectedAmountUsd = expectedAmountUsd,
            DueDate = dueDate,
            OriginalDueDate = dueDate
        };
    }
}
