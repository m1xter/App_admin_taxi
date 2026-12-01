using TaxiAdmin.Application.Common.Exceptions;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Domain.Interfaces;

namespace TaxiAdmin.Application.Services;

public class TaxiService : ITaxiService
{
    private readonly ITaxiRepository _taxiRepository;
    private readonly IConnectionChecker _connectionChecker;

    public TaxiService(ITaxiRepository taxiRepository, IConnectionChecker connectionChecker)
    {
        _taxiRepository = taxiRepository;
        _connectionChecker = connectionChecker;
    }

    public async Task<IReadOnlyList<TaxiDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (!await _connectionChecker.IsAvailableAsync(cancellationToken))
        {
            throw new InfrastructureUnavailableException("Supabase is not configured");
        }

        var taxis = await _taxiRepository.GetAllAsync(cancellationToken);

        return taxis
            .Select(taxi => new TaxiDto(
                taxi.Id,
                taxi.Plate,
                taxi.DriverName,
                taxi.Status.ToString().ToLowerInvariant(),
                taxi.CreatedAt))
            .ToList();
    }
}
