using Microsoft.EntityFrameworkCore;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Infrastructure.Persistence.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly TaxiAdminDbContext _context;

    public DriverRepository(TaxiAdminDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DriverDto>> GetAllAsync(bool onlyActive, CancellationToken cancellationToken = default)
    {
        var query = _context.Drivers.AsNoTracking();

        if (onlyActive)
        {
            query = query.Where(d => d.IsActive);
        }

        return await query
            .OrderBy(d => d.FullName)
            .Select(d => new DriverDto(
                d.Id,
                d.FullName,
                d.LicenseNumber,
                d.PhoneNumber,
                d.IsActive,
                d.Taxis.Count,
                d.Trips.Count(trip => trip.Status == TripStatus.Completed),
                d.Trips.Where(trip => trip.Status == TripStatus.Completed).Sum(trip => trip.Fare)))
            .ToListAsync(cancellationToken);
    }

    public Task<Driver?> GetWithTaxisAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Drivers
            .AsNoTracking()
            .Include(d => d.Taxis.OrderBy(t => t.Plate))
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
}
