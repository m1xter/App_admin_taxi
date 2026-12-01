namespace Core.Application.Exceptions;

/// <summary>
/// Se lanza cuando un registro fue modificado por otra operación entre su lectura y su guardado
/// (concurrencia optimista). La infraestructura traduce a esta excepción el error propio de la base de datos
/// para que las capas superiores no dependan de EF Core. La API la responde con 409.
/// </summary>
public class ConcurrencyConflictException : Exception
{
    /// <summary>Crea la excepción con el mensaje estándar en español.</summary>
    public ConcurrencyConflictException(Exception? innerException = null)
        : base(
            "El registro fue modificado por otra operación al mismo tiempo. Consulte su estado actual e intente nuevamente.",
            innerException)
    {
    }
}
