using Core.Application.DTOs;
using Core.Domain.Common;
using Core.Application.Interfaces;
using Core.Application.Interfaces.Repositories;
using Core.Domain.Enums;

namespace Core.Application.Services;

/// <summary>
/// Orquesta los casos de uso de las unidades. Consulta los datos de otros registros que las reglas
/// necesitan y delega la validación de la transición en la entidad.
/// </summary>
public class VehicleService(
    IVehicleRepository vehicleRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider) : IVehicleService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<VehicleDto>> GetAllAsync(OperationalStatus? status, CancellationToken cancellationToken = default) =>
        vehicleRepository.GetAllAsync(status, cancellationToken);

    /// <inheritdoc />
    public async Task<VehicleDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await vehicleRepository.GetDtoByIdAsync(id, cancellationToken)
        ?? throw new KeyNotFoundException($"No existe el vehículo con id {id}.");

    /// <inheritdoc />
    public async Task ChangeStatusAsync(
        Guid id,
        OperationalStatus status,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicleRepository.GetForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe el vehículo con id {id}.");

        // Solo se consultan los datos externos que la transición solicitada realmente necesita.
        var hasOpenAssignment = status == OperationalStatus.OutOfService
            && await vehicleRepository.HasOpenAssignmentAsync(id, cancellationToken);

        var overdueFees = vehicle.OperationalStatus == OperationalStatus.Suspended && status == OperationalStatus.Active
            ? await vehicleRepository.CountOverdueFeesAsync(
                id, VenezuelaDate.Today(dateTimeProvider.UtcNow), cancellationToken)
            : 0;

        vehicle.ChangeStatus(status, reason, dateTimeProvider.UtcNow, hasOpenAssignment, overdueFees);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>Casos de uso de las personas.</summary>
public class PersonService(IPersonRepository personRepository) : IPersonService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<PersonDto>> GetAllAsync(PersonRole? role, CancellationToken cancellationToken = default) =>
        personRepository.GetAllAsync(role, cancellationToken);
}

/// <summary>Casos de uso de las cuotas.</summary>
public class FeeService(IFeeRepository feeRepository, IDateTimeProvider dateTimeProvider) : IFeeService
{
    // Tope de registros por página para evitar consultas excesivamente grandes.
    private const int MaxPageSize = 50;

    /// <inheritdoc />
    public Task<PagedResult<FeeDto>> GetPagedAsync(
        FeeStatus? status,
        Guid? vehicleId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        feeRepository.GetPagedAsync(
            status,
            vehicleId,
            Math.Max(page, 1),
            Math.Clamp(pageSize, 1, MaxPageSize),
            VenezuelaDate.Today(dateTimeProvider.UtcNow),
            cancellationToken);
}

/// <summary>Reporta el estado de la API y de la conexión con la base de datos.</summary>
public class HealthService(IConnectionChecker connectionChecker, IDateTimeProvider dateTimeProvider) : IHealthService
{
    /// <inheritdoc />
    public async Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var isConnected = await connectionChecker.IsAvailableAsync(cancellationToken);

        return new HealthStatusDto(
            Status: "ok",
            Service: "Presentation.API",
            Framework: ".NET 10",
            Database: isConnected ? "conectada" : "no disponible",
            Timestamp: dateTimeProvider.UtcNow);
    }
}
