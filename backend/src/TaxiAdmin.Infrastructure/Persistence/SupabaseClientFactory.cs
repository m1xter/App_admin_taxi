using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaxiAdmin.Infrastructure.Configuration;

namespace TaxiAdmin.Infrastructure.Persistence;

public class SupabaseClientFactory
{
    private readonly SupabaseOptions _options;
    private readonly ILogger<SupabaseClientFactory> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private Supabase.Client? _client;

    public SupabaseClientFactory(
        IOptions<SupabaseOptions> options,
        ILogger<SupabaseClientFactory> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_options.Url) &&
        !string.IsNullOrWhiteSpace(_options.Key);

    public async Task<Supabase.Client?> GetClientAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            _logger.LogWarning("Supabase is not configured. Set Supabase:Url and Supabase:Key.");
            return null;
        }

        if (_client is not null)
        {
            return _client;
        }

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (_client is not null)
            {
                return _client;
            }

            var supabaseOptions = new Supabase.SupabaseOptions
            {
                AutoConnectRealtime = false
            };

            _client = new Supabase.Client(_options.Url, _options.Key, supabaseOptions);
            await _client.InitializeAsync();
            _logger.LogInformation("Supabase client initialized.");
            return _client;
        }
        finally
        {
            _lock.Release();
        }
    }
}
