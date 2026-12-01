using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Domain.Entities;

public class Taxi
{
    public Guid Id { get; set; }
    public string Plate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public TaxiStatus Status { get; set; } = TaxiStatus.Available;
    public DateTime CreatedAt { get; set; }

    public Guid? DriverId { get; set; }
    public Driver? Driver { get; set; }

    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
