using Core.Domain.Common;

namespace Core.Domain.Entities;

/// <summary>
/// Tasa de cambio oficial Bs/USD de un día (fuente BCV). Existe una sola por día y es la
/// que se aplica a todas las operaciones en bolívares de esa fecha.
/// </summary>
public class ExchangeRate : BaseEntity
{
    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar Create.
    private ExchangeRate()
    {
    }

    /// <summary>Fecha local de Venezuela a la que corresponde la tasa. Es única.</summary>
    public DateOnly Date { get; private set; }

    /// <summary>Bolívares por cada 1 USD. Se almacena con 4 decimales para no truncar la tasa.</summary>
    public decimal BsPerUsd { get; private set; }

    /// <summary>Fuente de la tasa (por ejemplo, BCV).</summary>
    public string Source { get; private set; } = string.Empty;

    /// <summary>Crea la tasa de un día validando que sea positiva y tenga fuente.</summary>
    /// <exception cref="ArgumentException">Si la tasa no es mayor que 0 o falta la fuente.</exception>
    public static ExchangeRate Create(DateOnly date, decimal bsPerUsd, string source)
    {
        if (bsPerUsd <= 0)
        {
            throw new ArgumentException("La tasa de cambio debe ser mayor que 0.");
        }

        if (string.IsNullOrWhiteSpace(source))
        {
            throw new ArgumentException("La fuente de la tasa es obligatoria.");
        }

        return new ExchangeRate
        {
            Date = date,
            BsPerUsd = bsPerUsd,
            Source = source.Trim()
        };
    }

    /// <summary>
    /// Corrige el valor de la tasa. Solo es posible mientras ninguna operación la haya utilizado,
    /// porque la tasa es el respaldo inmutable de los pagos y egresos.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la tasa ya fue usada por alguna operación.</exception>
    /// <exception cref="ArgumentException">Si la nueva tasa no es mayor que 0.</exception>
    public void Correct(decimal newRate, bool usedByAnyOperation)
    {
        if (usedByAnyOperation)
        {
            throw new InvalidOperationException("La tasa ya fue utilizada por una operación y no puede modificarse.");
        }

        if (newRate <= 0)
        {
            throw new ArgumentException("La tasa de cambio debe ser mayor que 0.");
        }

        BsPerUsd = newRate;
    }
}
