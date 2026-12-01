using TaxiAdmin.Application.DTOs;

namespace TaxiAdmin.Application.Interfaces;

public interface ITaxiService
{
    Task<IReadOnlyList<TaxiDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
