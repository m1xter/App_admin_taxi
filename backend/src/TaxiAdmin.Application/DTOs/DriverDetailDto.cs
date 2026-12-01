using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.DTOs;

public record DriverDetailDto(
    Guid Id,
    string FullName,
    string LicenseNumber,
    string PhoneNumber,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<DriverTaxiDto> Taxis
);

public record DriverTaxiDto(
    Guid Id,
    string Plate,
    string Brand,
    string Model,
    TaxiStatus Status
);
