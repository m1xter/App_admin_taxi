namespace TaxiAdmin.Application.DTOs;

public record DriverDto(
    Guid Id,
    string FullName,
    string LicenseNumber,
    string PhoneNumber,
    bool IsActive,
    int TaxiCount,
    int CompletedTrips,
    decimal TotalEarnings
);
