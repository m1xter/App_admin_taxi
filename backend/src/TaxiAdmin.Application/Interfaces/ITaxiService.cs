using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Interfaces;

public interface ITaxiService
{
    Task<IReadOnlyList<TaxiDto>> GetAllAsync(TaxiStatus? status, CancellationToken cancellationToken = default);
    Task<TaxiDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(Guid id, TaxiStatus status, CancellationToken cancellationToken = default);
}
