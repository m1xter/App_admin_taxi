using Core.Application.DTOs;
using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Application.Interfaces.Repositories;

/// <summary>Acceso a datos de las unidades vehiculares.</summary>
public interface IVehicleRepository
{
    /// <summary>Lectura optimizada (sin seguimiento) de las unidades, proyectada directamente a DTO.</summary>
    Task<IReadOnlyList<VehicleDto>> GetAllAsync(OperationalStatus? status, CancellationToken cancellationToken = default);

    /// <summary>Lectura optimizada de una unidad, proyectada a DTO; nulo si no existe.</summary>
    Task<VehicleDto?> GetDtoByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Obtiene la entidad con seguimiento de cambios para poder modificarla.</summary>
    Task<Vehicle?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Indica si la unidad tiene una asignación de conductor abierta.</summary>
    Task<bool> HasOpenAssignmentAsync(Guid vehicleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cuenta las cuotas vencidas de la unidad a la fecha local de Venezuela indicada.
    /// Incluye las ya marcadas como Overdue y las Pending cuya fecha límite ya pasó
    /// (el vencimiento se deriva en la consulta porque no hay un proceso que las envejezca).
    /// </summary>
    Task<int> CountOverdueFeesAsync(Guid vehicleId, DateOnly today, CancellationToken cancellationToken = default);
}

/// <summary>Acceso a datos de las personas.</summary>
public interface IPersonRepository
{
    /// <summary>Lectura optimizada de las personas; el filtro por rol incluye a quienes tienen rol Ambos.</summary>
    Task<IReadOnlyList<PersonDto>> GetAllAsync(PersonRole? role, CancellationToken cancellationToken = default);
}

/// <summary>Acceso a datos de las cuotas.</summary>
public interface IFeeRepository
{
    /// <summary>
    /// Lectura paginada de cuotas con filtros opcionales, resuelta en consultas sin N+1.
    /// El estado efectivo (Pending vs Overdue) se deriva con <paramref name="today"/> (fecha local de Venezuela).
    /// </summary>
    Task<PagedResult<FeeDto>> GetPagedAsync(
        FeeStatus? status,
        Guid? vehicleId,
        int page,
        int pageSize,
        DateOnly today,
        CancellationToken cancellationToken = default);
}
