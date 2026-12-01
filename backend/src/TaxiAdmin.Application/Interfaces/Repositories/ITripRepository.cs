using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Interfaces.Repositories;

public interface ITripRepository
{
    Task<PagedResult<TripDto>> GetPagedAsync(
        TripStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
