using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Interfaces.Repositories;

public interface ITaxiRepository
{
    Task<IReadOnlyList<TaxiDto>> GetAllAsync(TaxiStatus? status, CancellationToken cancellationToken = default);
    Task<TaxiDetailDto?> GetDetailAsync(Guid id, int recentTripsCount, CancellationToken cancellationToken = default);
    Task<Taxi?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task LoadActiveTripsAsync(Taxi taxi, CancellationToken cancellationToken = default);
}
