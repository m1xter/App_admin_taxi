namespace Core.Domain.Enums;

/// <summary>
/// Etiquetas en español de las enumeraciones, para usarlas en mensajes dirigidos al usuario.
/// </summary>
public static class EnumLabels
{
    /// <summary>Devuelve el nombre en español de un estado operativo.</summary>
    public static string ToLabel(this OperationalStatus status) => status switch
    {
        OperationalStatus.Active => "Activo",
        OperationalStatus.UnderMaintenance => "En Mantenimiento",
        OperationalStatus.Suspended => "Suspendido",
        OperationalStatus.OutOfService => "Fuera de Servicio",
        _ => status.ToString()
    };
}
