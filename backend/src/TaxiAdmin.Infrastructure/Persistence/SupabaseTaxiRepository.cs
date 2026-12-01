using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Domain.Enums;
using TaxiAdmin.Domain.Interfaces;

namespace TaxiAdmin.Infrastructure.Persistence;

public class SupabaseTaxiRepository : ITaxiRepository
{
    private readonly SupabaseClientFactory _clientFactory;

    public SupabaseTaxiRepository(SupabaseClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<IReadOnlyList<Taxi>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var client = await _clientFactory.GetClientAsync(cancellationToken);
        if (client is null)
        {
            return [];
        }

        var response = await client.From<SupabaseTaxiRecord>().Get();
        return response.Models.Select(MapToDomain).ToList();
    }

    public async Task<Taxi?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await _clientFactory.GetClientAsync(cancellationToken);
        if (client is null)
        {
            return null;
        }

        var response = await client
            .From<SupabaseTaxiRecord>()
            .Where(x => x.Id == id)
            .Get();

        var record = response.Models.FirstOrDefault();
        return record is null ? null : MapToDomain(record);
    }

    private static Taxi MapToDomain(SupabaseTaxiRecord record) => new()
    {
        Id = record.Id,
        Plate = record.Plate,
        DriverName = record.DriverName,
        Status = ParseStatus(record.Status),
        CreatedAt = record.CreatedAt
    };

    private static TaxiStatus ParseStatus(string status) => status.ToLowerInvariant() switch
    {
        "busy" => TaxiStatus.Busy,
        "offline" => TaxiStatus.Offline,
        _ => TaxiStatus.Available
    };
}
