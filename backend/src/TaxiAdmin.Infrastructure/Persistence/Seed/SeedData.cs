using TaxiAdmin.Domain.Entities;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Infrastructure.Persistence.Seed;

internal static class SeedData
{
    private static readonly DateTime SeedDate = new(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);

    private static readonly Guid JuanId = Guid.Parse("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01");
    private static readonly Guid MariaId = Guid.Parse("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c02");
    private static readonly Guid CarlosId = Guid.Parse("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c03");

    private static readonly Guid Taxi1Id = Guid.Parse("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a01");
    private static readonly Guid Taxi2Id = Guid.Parse("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a02");
    private static readonly Guid Taxi3Id = Guid.Parse("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a03");
    private static readonly Guid Taxi4Id = Guid.Parse("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a04");

    public static IReadOnlyList<Driver> Drivers { get; } =
    [
        new() { Id = JuanId, FullName = "Juan Pérez", LicenseNumber = "LIC-0001", PhoneNumber = "+57 300 111 2233", IsActive = true, CreatedAt = SeedDate },
        new() { Id = MariaId, FullName = "María López", LicenseNumber = "LIC-0002", PhoneNumber = "+57 301 444 5566", IsActive = true, CreatedAt = SeedDate },
        new() { Id = CarlosId, FullName = "Carlos Gómez", LicenseNumber = "LIC-0003", PhoneNumber = "+57 302 777 8899", IsActive = false, CreatedAt = SeedDate }
    ];

    public static IReadOnlyList<Taxi> Taxis { get; } =
    [
        new() { Id = Taxi1Id, Plate = "ABC-123", Brand = "Hyundai", Model = "Accent", Year = 2022, Status = TaxiStatus.Available, DriverId = JuanId, CreatedAt = SeedDate },
        new() { Id = Taxi2Id, Plate = "XYZ-789", Brand = "Kia", Model = "Picanto", Year = 2023, Status = TaxiStatus.Busy, DriverId = MariaId, CreatedAt = SeedDate },
        new() { Id = Taxi3Id, Plate = "DEF-456", Brand = "Chevrolet", Model = "Spark", Year = 2020, Status = TaxiStatus.Available, DriverId = JuanId, CreatedAt = SeedDate },
        new() { Id = Taxi4Id, Plate = "GHI-012", Brand = "Renault", Model = "Logan", Year = 2019, Status = TaxiStatus.Offline, DriverId = null, CreatedAt = SeedDate }
    ];

    public static IReadOnlyList<Trip> Trips { get; } =
    [
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e01"),
            Origin = "Centro Histórico", Destination = "Aeropuerto", DistanceKm = 12.50m, Fare = 38000m,
            Status = TripStatus.Completed, RequestedAt = SeedDate.AddHours(1), CompletedAt = SeedDate.AddMinutes(90),
            TaxiId = Taxi1Id, DriverId = JuanId
        },
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e02"),
            Origin = "Bocagrande", Destination = "Manga", DistanceKm = 6.20m, Fare = 15000m,
            Status = TripStatus.Completed, RequestedAt = SeedDate.AddHours(3), CompletedAt = SeedDate.AddMinutes(198),
            TaxiId = Taxi1Id, DriverId = JuanId
        },
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e03"),
            Origin = "Terminal de Transportes", Destination = "Castillo Grande", DistanceKm = 15.80m, Fare = 42000m,
            Status = TripStatus.InProgress, RequestedAt = SeedDate.AddHours(5),
            TaxiId = Taxi2Id, DriverId = MariaId
        },
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e04"),
            Origin = "Getsemaní", Destination = "Crespo", DistanceKm = 4.10m, Fare = 11000m,
            Status = TripStatus.Completed, RequestedAt = SeedDate.AddHours(2), CompletedAt = SeedDate.AddMinutes(132),
            TaxiId = Taxi2Id, DriverId = MariaId
        },
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e05"),
            Origin = "El Laguito", Destination = "Pie de la Popa", DistanceKm = 7.30m, Fare = 17000m,
            Status = TripStatus.Cancelled, RequestedAt = SeedDate.AddHours(4),
            TaxiId = Taxi3Id, DriverId = JuanId
        },
        new()
        {
            Id = Guid.Parse("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e06"),
            Origin = "Marbella", Destination = "Centro Histórico", DistanceKm = 3.40m, Fare = 9000m,
            Status = TripStatus.Requested, RequestedAt = SeedDate.AddHours(6),
            TaxiId = Taxi3Id, DriverId = JuanId
        }
    ];
}
