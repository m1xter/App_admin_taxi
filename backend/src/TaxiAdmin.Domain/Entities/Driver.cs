namespace TaxiAdmin.Domain.Entities;

public class Driver
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<Taxi> Taxis { get; set; } = new List<Taxi>();
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
