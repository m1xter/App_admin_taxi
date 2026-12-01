using Core.Application.DTOs;
using Core.Application.Interfaces.Repositories;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

/// <summary>Repositorio de cuotas con paginación y proyección a DTO.</summary>
public class FeeRepository(ApplicationDbContext context) : IFeeRepository
{
    /// <inheritdoc />
    public async Task<PagedResult<FeeDto>> GetPagedAsync(
        FeeStatus? status,
        Guid? vehicleId,
        int page,
        int pageSize,
        DateOnly today,
        CancellationToken cancellationToken = default)
    {
        var query = context.Fees.AsNoTracking();

        if (status.HasValue)
        {
            // El estado efectivo combina el valor persistido con el envejecimiento derivado de la fecha.
            query = status.Value switch
            {
                FeeStatus.Overdue => query.Where(f =>
                    f.Status == FeeStatus.Overdue
                    || (f.Status == FeeStatus.Pending && f.DueDate < today)),
                FeeStatus.Pending => query.Where(f =>
                    f.Status == FeeStatus.Pending && f.DueDate >= today),
                _ => query.Where(f => f.Status == status.Value)
            };
        }

        if (vehicleId.HasValue)
        {
            query = query.Where(f => f.VehicleId == vehicleId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Orden estable (fecha límite y luego Id) para que la paginación no repita ni omita filas.
        // La proyección resuelve la placa y el responsable con JOIN, evitando el problema N+1.
        // Status del DTO: Pending vencida se expone como Overdue aunque aún no se haya persistido el envejecimiento.
        var items = await query
            .OrderBy(f => f.DueDate)
            .ThenBy(f => f.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => new FeeDto(
                f.Id,
                f.VehicleId,
                f.Vehicle.Plate,
                f.Responsible.FullName,
                f.Concept,
                f.Reason,
                f.Period,
                f.ExpectedAmountUsd,
                f.DueDate,
                f.Status == FeeStatus.Pending && f.DueDate < today
                    ? FeeStatus.Overdue
                    : f.Status,
                f.ReceiptNumber))
            .ToListAsync(cancellationToken);

        return new PagedResult<FeeDto>(items, page, pageSize, totalCount);
    }
}
