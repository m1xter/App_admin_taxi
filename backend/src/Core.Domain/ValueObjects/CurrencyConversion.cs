using Core.Domain.Common;
using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Domain.ValueObjects;

/// <summary>
/// Resultado de convertir un monto a su equivalente en USD.
/// El equivalente siempre lo calcula el sistema; nunca se captura a mano.
/// </summary>
/// <param name="ExchangeRateId">Tasa enlazada a la operación; nulo cuando la moneda es USD.</param>
/// <param name="AppliedRate">Copia inmutable de la tasa aplicada (1 cuando la moneda es USD).</param>
/// <param name="UsdEquivalentAmount">Monto equivalente en USD, redondeado a 2 decimales.</param>
public readonly record struct CurrencyConversion(
    Guid? ExchangeRateId,
    decimal AppliedRate,
    decimal UsdEquivalentAmount)
{
    /// <summary>
    /// Calcula la conversión de un monto. En VES exige que exista la tasa del día actual en Venezuela.
    /// </summary>
    /// <exception cref="ArgumentException">Si el monto no es mayor que 0.</exception>
    /// <exception cref="InvalidOperationException">Si la moneda es VES y no hay tasa vigente del día.</exception>
    public static CurrencyConversion Calculate(
        Currency currency,
        decimal amount,
        ExchangeRate? currentRate,
        DateTime nowUtc)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("El monto debe ser mayor que 0.");
        }

        // En dólares la tasa aplicada es 1 y no se enlaza ninguna tasa de cambio.
        if (currency == Currency.USD)
        {
            return new CurrencyConversion(null, 1m, Math.Round(amount, 2, MidpointRounding.AwayFromZero));
        }

        var today = VenezuelaDate.Today(nowUtc);

        // Sin la tasa oficial del día no se admiten operaciones en bolívares.
        if (currentRate is null || currentRate.Date != today)
        {
            throw new InvalidOperationException(
                $"No hay tasa de cambio registrada para el {today:yyyy-MM-dd}. Registre la tasa del día antes de operar en bolívares.");
        }

        var equivalent = Math.Round(amount / currentRate.BsPerUsd, 2, MidpointRounding.AwayFromZero);
        return new CurrencyConversion(currentRate.Id, currentRate.BsPerUsd, equivalent);
    }
}
