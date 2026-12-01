using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Domain.Entities;

public class Trip
{
    public Guid Id { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public decimal Fare { get; set; }
    public TripStatus Status { get; set; } = TripStatus.Requested;
    public DateTime RequestedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Guid TaxiId { get; set; }
    public Taxi Taxi { get; set; } = null!;

    public Guid DriverId { get; set; }
    public Driver Driver { get; set; } = null!;
}
