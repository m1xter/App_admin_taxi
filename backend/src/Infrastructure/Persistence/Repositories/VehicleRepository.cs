using System.Linq.Expressions;
using Core.Application.DTOs;
using Core.Application.Interfaces.Repositories;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

/// <summary>Repositorio de unidades vehiculares con consultas optimizadas de EF Core.</summary>
public class VehicleRepository(ApplicationDbContext context) : IVehicleRepository
{
    // Proyección reutilizable a DTO: EF solo selecciona las columnas necesarias y resuelve
    // el nombre del propietario con un JOIN, sin consultas adicionales (sin N+1).
    private static readonly Expression<Func<Vehicle, VehicleDto>> ToDto = v => new VehicleDto(
        v.Id,
        v.ControlNumber,
        v.Plate,
        v.Brand,
        v.Model,
        v.Year,
        v.Color,
        v.OperationalStatus,
        v.StatusReason,
        v.InsuranceExpiry,
        v.OwnerId,
        v.Owner.FullName);

    /// <inheritdoc />
    public async Task<IReadOnlyList<VehicleDto>> GetAllAsync(
        OperationalStatus? status,
        CancellationToken cancellationToken = default)
    {
        // AsNoTracking: es una lectura, no hace falta el seguimiento de cambios.
        var query = context.Vehicles.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(v => v.OperationalStatus == status.Value);
        }

        return await query
            .OrderBy(v => v.ControlNumber)
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<VehicleDto?> GetDtoByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Vehicle?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Vehicles.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasOpenAssignmentAsync(Guid vehicleId, CancellationToken cancellationToken = default) =>
        context.VehicleAssignments.AnyAsync(a => a.VehicleId == vehicleId && a.EndDateUtc == null, cancellationToken);

    /// <inheritdoc />
    public Task<int> CountOverdueFeesAsync(
        Guid vehicleId,
        DateOnly today,
        CancellationToken cancellationToken = default) =>
        // El vencimiento se deriva: Pending con DueDate < hoy cuenta igual que Overdue persistido.
        // Sin esto, una unidad con más de dos cuotas impagas ya vencidas podría reactivarse.
        context.Fees.CountAsync(
            f => f.VehicleId == vehicleId
                 && (f.Status == FeeStatus.Overdue
                     || (f.Status == FeeStatus.Pending && f.DueDate < today)),
            cancellationToken);
}
