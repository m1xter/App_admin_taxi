using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.DTOs;

public record TaxiDetailDto(
    Guid Id,
    string Plate,
    string Brand,
    string Model,
    int Year,
    TaxiStatus Status,
    DateTime CreatedAt,
    TaxiDriverDto? Driver,
    int CompletedTrips,
    decimal TotalRevenue,
    IReadOnlyList<TripDto> RecentTrips
);

public record TaxiDriverDto(
    Guid Id,
    string FullName,
    string PhoneNumber
);
