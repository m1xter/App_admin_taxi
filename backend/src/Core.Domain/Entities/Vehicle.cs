using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Unidad vehicular afiliada a la línea. Protege las reglas de su flujo de estados operativos.
/// </summary>
public class Vehicle : BaseEntity
{
    /// <summary>Máximo de cuotas vencidas con el que una unidad puede seguir operando o reactivarse.</summary>
    public const int MaxOverdueFeesToOperate = 2;

    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar Create.
    private Vehicle()
    {
    }

    /// <summary>Número de control interno de la línea. Es único.</summary>
    public string ControlNumber { get; private set; } = string.Empty;

    /// <summary>Placa del vehículo. Es única.</summary>
    public string Plate { get; private set; } = string.Empty;

    /// <summary>Marca del vehículo.</summary>
    public string Brand { get; private set; } = string.Empty;

    /// <summary>Modelo del vehículo.</summary>
    public string Model { get; private set; } = string.Empty;

    /// <summary>Año de fabricación.</summary>
    public int Year { get; private set; }

    /// <summary>Color del vehículo.</summary>
    public string Color { get; private set; } = string.Empty;

    /// <summary>Serial de carrocería. Es único.</summary>
    public string BodySerial { get; private set; } = string.Empty;

    /// <summary>Serial de motor. Es único.</summary>
    public string EngineSerial { get; private set; } = string.Empty;

    /// <summary>Estado operativo actual de la unidad.</summary>
    public OperationalStatus OperationalStatus { get; private set; } = OperationalStatus.Active;

    /// <summary>Motivo del estado actual. Es obligatorio en Suspendido y Fuera de Servicio.</summary>
    public string? StatusReason { get; private set; }

    /// <summary>Fecha de vencimiento de la póliza de responsabilidad civil vehicular (RCV).</summary>
    public DateOnly InsuranceExpiry { get; private set; }

    /// <summary>Identificador del socio propietario.</summary>
    public Guid OwnerId { get; private set; }

    /// <summary>Socio propietario de la unidad.</summary>
    public Person Owner { get; private set; } = null!;

    /// <summary>
    /// Token de concurrencia optimista. Se mapea a la columna de sistema xmin de PostgreSQL, que cambia
    /// con cada actualización de la fila. Evita que dos operaciones simultáneas sobreescriban el estado de la unidad.
    /// </summary>
    public uint Version { get; private set; }

    /// <summary>Crea una unidad en estado Activo validando sus datos y que el propietario sea socio.</summary>
    /// <exception cref="ArgumentException">Si faltan datos obligatorios.</exception>
    /// <exception cref="InvalidOperationException">Si el propietario no tiene rol Socio o Ambos.</exception>
    public static Vehicle Create(
        string controlNumber,
        string plate,
        string brand,
        string model,
        int year,
        string color,
        string bodySerial,
        string engineSerial,
        DateOnly insuranceExpiry,
        Person owner)
    {
        if (string.IsNullOrWhiteSpace(controlNumber) || string.IsNullOrWhiteSpace(plate))
        {
            throw new ArgumentException("El número de control y la placa son obligatorios.");
        }

        if (string.IsNullOrWhiteSpace(bodySerial) || string.IsNullOrWhiteSpace(engineSerial))
        {
            throw new ArgumentException("Los seriales de carrocería y motor son obligatorios.");
        }

        if (!owner.IsPartner)
        {
            throw new InvalidOperationException("El propietario de una unidad debe tener rol Socio o Ambos.");
        }

        return new Vehicle
        {
            ControlNumber = controlNumber.Trim(),
            Plate = plate.Trim().ToUpperInvariant(),
            Brand = brand.Trim(),
            Model = model.Trim(),
            Year = year,
            Color = color.Trim(),
            BodySerial = bodySerial.Trim(),
            EngineSerial = engineSerial.Trim(),
            InsuranceExpiry = insuranceExpiry,
            OwnerId = owner.Id,
            Owner = owner
        };
    }

    /// <summary>Indica si la póliza RCV está vigente a la fecha UTC indicada.</summary>
    public bool IsInsuranceValid(DateTime nowUtc) => InsuranceExpiry >= VenezuelaDate.TodayUtc(nowUtc);

    /// <summary>Indica si la unidad puede recibir una asignación: debe estar Activa y con RCV vigente.</summary>
    public bool CanBeAssigned(DateTime nowUtc) =>
        OperationalStatus == OperationalStatus.Active && IsInsuranceValid(nowUtc);

    /// <summary>
    /// Cambia el estado operativo aplicando el flujo de transiciones permitido.
    /// Las condiciones que dependen de otros registros las calcula la capa de aplicación y llegan como parámetros.
    /// </summary>
    /// <param name="newStatus">Estado destino.</param>
    /// <param name="reason">Motivo; obligatorio para Suspendido y Fuera de Servicio.</param>
    /// <param name="nowUtc">Instante actual en UTC, para validar vigencias.</param>
    /// <param name="hasOpenAssignment">Indica si la unidad tiene una asignación abierta.</param>
    /// <param name="overdueFees">Cantidad de cuotas vencidas de la unidad.</param>
    /// <exception cref="InvalidOperationException">Si la transición o sus condiciones no se cumplen.</exception>
    /// <exception cref="ArgumentException">Si el destino no está definido o falta el motivo cuando es obligatorio.</exception>
    public void ChangeStatus(
        OperationalStatus newStatus,
        string? reason,
        DateTime nowUtc,
        bool hasOpenAssignment = false,
        int overdueFees = 0)
    {
        // El convertidor JSON puede aceptar enteros; un valor fuera del enum (por ejemplo 99) no
        // coincide con ningún case y, sin este rechazo, se persistiría un estado indefinido.
        if (!Enum.IsDefined(newStatus))
        {
            throw new ArgumentException($"El estado operativo '{(int)newStatus}' no es un destino válido.");
        }

        // Fuera de Servicio es terminal: no admite ninguna transición posterior.
        if (OperationalStatus == OperationalStatus.OutOfService)
        {
            throw new InvalidOperationException("La unidad está Fuera de Servicio y no admite más cambios de estado.");
        }

        if (newStatus == OperationalStatus)
        {
            throw new InvalidOperationException($"La unidad ya se encuentra en estado {newStatus.ToLabel()}.");
        }

        switch (newStatus)
        {
            case OperationalStatus.UnderMaintenance:
                // Solo una unidad Activa puede pasar a mantenimiento.
                if (OperationalStatus != OperationalStatus.Active)
                {
                    throw InvalidTransition(newStatus);
                }

                break;

            case OperationalStatus.Active:
                // Ninguna unidad vuelve a Activo con la RCV vencida.
                if (!IsInsuranceValid(nowUtc))
                {
                    throw new InvalidOperationException(
                        "La unidad no puede pasar a Activo con la póliza de responsabilidad civil vencida.");
                }

                // Levantar una suspensión exige que la unidad no supere el máximo de cuotas vencidas.
                if (OperationalStatus == OperationalStatus.Suspended && overdueFees > MaxOverdueFeesToOperate)
                {
                    throw new InvalidOperationException(
                        $"No se puede levantar la suspensión: la unidad tiene {overdueFees} cuotas vencidas (máximo {MaxOverdueFeesToOperate}).");
                }

                break;

            case OperationalStatus.Suspended:
                if (OperationalStatus is not (OperationalStatus.Active or OperationalStatus.UnderMaintenance))
                {
                    throw InvalidTransition(newStatus);
                }

                RequireReason(reason);
                break;

            case OperationalStatus.OutOfService:
                RequireReason(reason);

                // No se puede retirar una unidad que todavía tiene un conductor asignado.
                if (hasOpenAssignment)
                {
                    throw new InvalidOperationException("La unidad tiene una asignación abierta y no puede salir de servicio.");
                }

                break;

            default:
                // Defensa en profundidad: cualquier destino que no forme parte del flujo queda rechazado.
                throw new ArgumentException($"El estado operativo '{newStatus}' no es un destino válido.");
        }

        OperationalStatus = newStatus;

        // El motivo solo se conserva en los estados que lo exigen.
        StatusReason = newStatus is OperationalStatus.Active or OperationalStatus.UnderMaintenance
            ? null
            : reason!.Trim();
    }

    private InvalidOperationException InvalidTransition(OperationalStatus target) =>
        new($"Transición de estado no permitida: {OperationalStatus.ToLabel()} → {target.ToLabel()}.");

    private static void RequireReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("El motivo es obligatorio para este cambio de estado.");
        }
    }
}
