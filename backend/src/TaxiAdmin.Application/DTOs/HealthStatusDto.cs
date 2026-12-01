namespace TaxiAdmin.Application.DTOs;

public record HealthStatusDto(
    string Status,
    string Service,
    string Framework,
    string Database,
    DateTime Timestamp
);
