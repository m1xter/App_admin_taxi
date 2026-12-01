namespace TaxiAdmin.Application.DTOs;

public record HealthStatusDto(
    string Status,
    string Service,
    string Framework,
    string Supabase,
    DateTime Timestamp
);
