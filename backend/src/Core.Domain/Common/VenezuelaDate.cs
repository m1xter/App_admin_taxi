namespace Core.Domain.Common;

/// <summary>
/// Utilidades de fecha para la zona horaria de Venezuela (America/Caracas, UTC−4 sin horario de verano).
/// </summary>
public static class VenezuelaDate
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(-4);

    /// <summary>Devuelve la fecha local de Venezuela correspondiente al instante UTC indicado.</summary>
    public static DateOnly Today(DateTime nowUtc) =>
        DateOnly.FromDateTime(nowUtc.Add(Offset));

    /// <summary>Devuelve la fecha UTC del instante indicado. Se usa para comparar vencimientos de documentos.</summary>
    public static DateOnly TodayUtc(DateTime nowUtc) =>
        DateOnly.FromDateTime(nowUtc);
}
