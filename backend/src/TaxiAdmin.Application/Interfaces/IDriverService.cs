using TaxiAdmin.Application.DTOs;

namespace TaxiAdmin.Application.Interfaces;

public interface IDriverService
{
    Task<IReadOnlyList<DriverDto>> GetAllAsync(bool onlyActive, CancellationToken cancellationToken = default);
    Task<DriverDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
