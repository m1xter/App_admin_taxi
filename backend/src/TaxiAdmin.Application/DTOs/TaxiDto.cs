namespace TaxiAdmin.Application.DTOs;

public record TaxiDto(
    Guid Id,
    string Plate,
    string DriverName,
    string Status,
    DateTime CreatedAt
);
