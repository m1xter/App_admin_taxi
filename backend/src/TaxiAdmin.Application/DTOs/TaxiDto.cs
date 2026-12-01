using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.DTOs;

public record TaxiDto(
    Guid Id,
    string Plate,
    string Brand,
    string Model,
    int Year,
    TaxiStatus Status,
    Guid? DriverId,
    string? DriverName,
    DateTime CreatedAt
);
