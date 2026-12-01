using TaxiAdmin.Application.DTOs;

namespace TaxiAdmin.Application.Interfaces;

public interface IHealthService
{
    Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default);
}
