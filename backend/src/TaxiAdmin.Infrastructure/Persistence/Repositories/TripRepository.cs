using Microsoft.EntityFrameworkCore;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Infrastructure.Persistence.Repositories;

public class TripRepository : ITripRepository
{
    private readonly TaxiAdminDbContext _context;

    public TripRepository(TaxiAdminDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TripDto>> GetPagedAsync(
        TripStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Trips.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.RequestedAt)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TripDto(
                t.Id,
                t.Origin,
                t.Destination,
                t.DistanceKm,
                t.Fare,
                t.Status,
                t.RequestedAt,
                t.CompletedAt,
                t.Taxi.Plate,
                t.Driver.FullName))
            .ToListAsync(cancellationToken);

        return new PagedResult<TripDto>(items, page, pageSize, totalCount);
    }
}
