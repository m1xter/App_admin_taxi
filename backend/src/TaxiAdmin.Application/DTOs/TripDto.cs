using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.DTOs;

public record TripDto(
    Guid Id,
    string Origin,
    string Destination,
    decimal DistanceKm,
    decimal Fare,
    TripStatus Status,
    DateTime RequestedAt,
    DateTime? CompletedAt,
    string TaxiPlate,
    string DriverName
);
