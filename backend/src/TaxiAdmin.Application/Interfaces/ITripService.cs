using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Interfaces;

public interface ITripService
{
    Task<PagedResult<TripDto>> GetPagedAsync(
        TripStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
