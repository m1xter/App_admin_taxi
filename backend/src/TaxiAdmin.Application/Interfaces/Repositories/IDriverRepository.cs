using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Domain.Entities;

namespace TaxiAdmin.Application.Interfaces.Repositories;

public interface IDriverRepository
{
    Task<IReadOnlyList<DriverDto>> GetAllAsync(bool onlyActive, CancellationToken cancellationToken = default);
    Task<Driver?> GetWithTaxisAsync(Guid id, CancellationToken cancellationToken = default);
}
