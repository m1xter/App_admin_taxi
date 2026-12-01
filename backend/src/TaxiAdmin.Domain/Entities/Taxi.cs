using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Domain.Entities;

public class Taxi
{
    public Guid Id { get; set; }
    public string Plate { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public TaxiStatus Status { get; set; } = TaxiStatus.Available;
    public DateTime CreatedAt { get; set; }
}
