using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Domain.Interfaces;

namespace TaxiAdmin.Application.Services;

public class HealthService : IHealthService
{
    private readonly IConnectionChecker _connectionChecker;

    public HealthService(IConnectionChecker connectionChecker)
    {
        _connectionChecker = connectionChecker;
    }

    public async Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var isConnected = await _connectionChecker.IsAvailableAsync(cancellationToken);

        return new HealthStatusDto(
            Status: "ok",
            Service: "TaxiAdmin.Api",
            Framework: ".NET 10",
            Supabase: isConnected ? "connected" : "not_configured",
            Timestamp: DateTime.UtcNow);
    }
}
