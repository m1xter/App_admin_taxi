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

/// <summary>Acceso a datos de usuarios de sistema (login).</summary>
public interface IUserRepository
{
    /// <summary>Busca un usuario activo por correo electrónico; nulo si no existe.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Busca un usuario activo por identificador; nulo si no existe.</summary>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>Persistencia de refresh tokens (hashes).</summary>
public interface IRefreshTokenRepository
{
    /// <summary>Añade un refresh token nuevo.</summary>
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default);

    /// <summary>Busca por hash del token; nulo si no existe.</summary>
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Revoca todos los refresh tokens activos del usuario.</summary>
    Task RevokeAllActiveForUserAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default);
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
