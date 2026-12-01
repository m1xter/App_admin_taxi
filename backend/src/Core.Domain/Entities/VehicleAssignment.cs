using Core.Domain.Common;

namespace Core.Domain.Entities;

/// <summary>
/// Asignación de un conductor a una unidad durante un período. Permite saber con exactitud
/// quién operó cada vehículo en cualquier jornada. Está activa mientras no tenga fecha de fin.
/// </summary>
public class VehicleAssignment : BaseEntity
{
    // Constructor privado: EF Core lo usa para materializar; el resto del código debe usar Open.
    private VehicleAssignment()
    {
    }

    /// <summary>Identificador de la unidad asignada.</summary>
    public Guid VehicleId { get; private set; }

    /// <summary>Unidad asignada.</summary>
    public Vehicle Vehicle { get; private set; } = null!;

    /// <summary>Identificador del conductor.</summary>
    public Guid DriverId { get; private set; }

    /// <summary>Conductor asignado.</summary>
    public Person Driver { get; private set; } = null!;

    /// <summary>Inicio de la asignación en UTC.</summary>
    public DateTime StartDateUtc { get; private set; }

    /// <summary>Fin de la asignación en UTC. Es nulo mientras la asignación siga abierta.</summary>
    public DateTime? EndDateUtc { get; private set; }

    /// <summary>Observaciones libres de la asignación.</summary>
    public string? Notes { get; private set; }

    /// <summary>Dato derivado: la asignación está activa mientras no tenga fecha de fin. No se persiste.</summary>
    public bool IsActive => EndDateUtc is null;

    /// <summary>
    /// Abre una asignación validando que la unidad pueda operar y que el conductor tenga
    /// rol y documentación vigentes.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la unidad o el conductor no cumplen las condiciones.</exception>
    public static VehicleAssignment Open(
        Vehicle vehicle,
        Person driver,
        DateTime startDateUtc,
        DateTime nowUtc,
        string? notes = null)
    {
        if (!vehicle.CanBeAssigned(nowUtc))
        {
            throw new InvalidOperationException(
                "La unidad debe estar Activa y con la póliza vigente para recibir una asignación.");
        }

        if (!driver.IsDriver)
        {
            throw new InvalidOperationException("La persona asignada debe tener rol Conductor o Ambos.");
        }

        if (!driver.IsLicenseValid(nowUtc) || !driver.IsMedicalCertificateValid(nowUtc))
        {
            throw new InvalidOperationException("El conductor debe tener la licencia y el certificado médico vigentes.");
        }

        return new VehicleAssignment
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            DriverId = driver.Id,
            Driver = driver,
            StartDateUtc = startDateUtc,
            Notes = notes
        };
    }

    /// <summary>Cierra la asignación en la fecha indicada.</summary>
    /// <exception cref="InvalidOperationException">Si la asignación ya estaba cerrada.</exception>
    /// <exception cref="ArgumentException">Si la fecha de fin es anterior a la de inicio.</exception>
    public void Close(DateTime endDateUtc)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("La asignación ya se encuentra cerrada.");
        }

        if (endDateUtc < StartDateUtc)
        {
            throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.");
        }

        EndDateUtc = endDateUtc;
    }
}
