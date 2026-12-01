using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Services;

public class TripService : ITripService
{
    private const int MaxPageSize = 50;

    private readonly ITripRepository _tripRepository;

    public TripService(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public Task<PagedResult<TripDto>> GetPagedAsync(
        TripStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(page, 1);
        var safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        return _tripRepository.GetPagedAsync(status, safePage, safePageSize, cancellationToken);
    }
}
