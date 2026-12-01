using Microsoft.EntityFrameworkCore;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Infrastructure.Persistence.Repositories;

public class TaxiRepository : ITaxiRepository
{
    private readonly TaxiAdminDbContext _context;

    public TaxiRepository(TaxiAdminDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TaxiDto>> GetAllAsync(TaxiStatus? status, CancellationToken cancellationToken = default)
    {
        var query = _context.Taxis.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        return await query
            .OrderBy(t => t.Plate)
            .Select(t => new TaxiDto(
                t.Id,
                t.Plate,
                t.Brand,
                t.Model,
                t.Year,
                t.Status,
                t.DriverId,
                t.Driver != null ? t.Driver.FullName : null,
                t.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public Task<TaxiDetailDto?> GetDetailAsync(Guid id, int recentTripsCount, CancellationToken cancellationToken = default) =>
        _context.Taxis
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TaxiDetailDto(
                t.Id,
                t.Plate,
                t.Brand,
                t.Model,
                t.Year,
                t.Status,
                t.CreatedAt,
                t.Driver == null
                    ? null
                    : new TaxiDriverDto(t.Driver.Id, t.Driver.FullName, t.Driver.PhoneNumber),
                t.Trips.Count(trip => trip.Status == TripStatus.Completed),
                t.Trips.Where(trip => trip.Status == TripStatus.Completed).Sum(trip => trip.Fare),
                t.Trips
                    .OrderByDescending(trip => trip.RequestedAt)
                    .Take(recentTripsCount)
                    .Select(trip => new TripDto(
                        trip.Id,
                        trip.Origin,
                        trip.Destination,
                        trip.DistanceKm,
                        trip.Fare,
                        trip.Status,
                        trip.RequestedAt,
                        trip.CompletedAt,
                        t.Plate,
                        trip.Driver.FullName))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Taxi?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Taxis.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task LoadActiveTripsAsync(Taxi taxi, CancellationToken cancellationToken = default) =>
        _context.Entry(taxi)
            .Collection(t => t.Trips)
            .Query()
            .Where(trip => trip.Status == TripStatus.Requested || trip.Status == TripStatus.InProgress)
            .LoadAsync(cancellationToken);
}
