using TaxiAdmin.Domain.Entities;

namespace TaxiAdmin.Domain.Interfaces;

public interface ITaxiRepository
{
    Task<IReadOnlyList<Taxi>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Taxi?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
