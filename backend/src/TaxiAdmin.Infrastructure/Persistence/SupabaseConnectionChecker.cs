using TaxiAdmin.Domain.Interfaces;

namespace TaxiAdmin.Infrastructure.Persistence;

public class SupabaseConnectionChecker : IConnectionChecker
{
    private readonly SupabaseClientFactory _clientFactory;

    public SupabaseConnectionChecker(SupabaseClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        if (!_clientFactory.IsConfigured)
        {
            return false;
        }

        var client = await _clientFactory.GetClientAsync(cancellationToken);
        return client is not null;
    }
}
