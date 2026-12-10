using Core.Application.DTOs;
using Core.Domain.Enums;

namespace Core.Application.Interfaces;

/// <summary>Unidad de trabajo: confirma en la base de datos todos los cambios pendientes.</summary>
public interface IUnitOfWork
{
    /// <summary>Guarda los cambios pendientes y devuelve la cantidad de registros afectados.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Proveedor de la fecha y hora actuales. Permite controlar el tiempo en las pruebas.</summary>
public interface IDateTimeProvider
{
    /// <summary>Instante actual en UTC.</summary>
    DateTime UtcNow { get; }
}

/// <summary>Verifica la disponibilidad de la base de datos.</summary>
public interface IConnectionChecker
{
    /// <summary>Indica si la base de datos responde.</summary>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}

/// <summary>Casos de uso sobre las unidades vehiculares.</summary>
public interface IVehicleService
{
    /// <summary>Lista las unidades, opcionalmente filtradas por estado operativo.</summary>
    Task<IReadOnlyList<VehicleDto>> GetAllAsync(OperationalStatus? status, CancellationToken cancellationToken = default);

    /// <summary>Obtiene una unidad por su identificador.</summary>
    /// <exception cref="KeyNotFoundException">Si la unidad no existe o está dada de baja.</exception>
    Task<VehicleDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Cambia el estado operativo de una unidad aplicando las reglas de negocio.</summary>
    /// <exception cref="KeyNotFoundException">Si la unidad no existe o está dada de baja.</exception>
    /// <exception cref="InvalidOperationException">Si la transición no está permitida.</exception>
    Task ChangeStatusAsync(Guid id, OperationalStatus status, string? reason, CancellationToken cancellationToken = default);
}

/// <summary>Casos de uso sobre las personas.</summary>
public interface IPersonService
{
    /// <summary>Lista las personas, opcionalmente filtradas por rol.</summary>
    Task<IReadOnlyList<PersonDto>> GetAllAsync(PersonRole? role, CancellationToken cancellationToken = default);
}

/// <summary>Casos de uso sobre las cuotas.</summary>
public interface IFeeService
{
    /// <summary>Lista las cuotas de forma paginada, con filtros opcionales por estado y unidad.</summary>
    Task<PagedResult<FeeDto>> GetPagedAsync(
        FeeStatus? status,
        Guid? vehicleId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}

/// <summary>Consulta del estado de salud de la API.</summary>
public interface IHealthService
{
    /// <summary>Devuelve el estado de la API y de su base de datos.</summary>
    Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default);
}

/// <summary>Autenticación de usuarios de sistema (login JWT + refresh).</summary>
public interface IAuthService
{
    /// <summary>
    /// Valida credenciales, aplica lockout y emite access + refresh (rotables).
    /// </summary>
    /// <exception cref="UnauthorizedAccessException">Credenciales inválidas o cuenta bloqueada.</exception>
    Task<AuthSessionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Rota el refresh token: revoca el actual y emite un par nuevo.
    /// </summary>
    /// <exception cref="UnauthorizedAccessException">Refresh inválido, expirado o revocado.</exception>
    Task<AuthSessionResult> RefreshAsync(string refreshTokenPlain, CancellationToken cancellationToken = default);

    /// <summary>Revoca el refresh indicado (logout de esta sesión).</summary>
    Task LogoutAsync(string? refreshTokenPlain, CancellationToken cancellationToken = default);
}
