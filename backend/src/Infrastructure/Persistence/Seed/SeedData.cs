using Core.Domain.Enums;

namespace Infrastructure.Persistence.Seed;

/// <summary>
/// Datos iniciales (seeding) de la base de datos. Usa identificadores y fechas fijos para que la
/// migración sea determinista. Se siembran con objetos anónimos porque las entidades de dominio
/// tienen setters privados y relaciones de navegación que HasData no admite.
/// Los textos descriptivos están en español porque se muestran al usuario.
/// </summary>
internal static class SeedData
{
    // Fecha fija de creación de todos los registros sembrados.
    private static readonly DateTime SeedDate = new(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);

    // Genera identificadores predecibles: el prefijo distingue la tabla y n el número de registro.
    private static Guid Id(char prefix, int n) => Guid.Parse($"{prefix}0000000-0000-0000-0000-{n:D12}");

    private static DateTime Utc(int y, int m, int d, int h = 12) => new(y, m, d, h, 0, 0, DateTimeKind.Utc);

    public static readonly Guid Person1 = Id('a', 1);
    public static readonly Guid Person2 = Id('a', 2);
    public static readonly Guid Person3 = Id('a', 3);
    public static readonly Guid Person4 = Id('a', 4);
    public static readonly Guid Person5 = Id('a', 5);

    public static readonly Guid Vehicle1 = Id('b', 1);
    public static readonly Guid Vehicle2 = Id('b', 2);
    public static readonly Guid Vehicle3 = Id('b', 3);
    public static readonly Guid Vehicle4 = Id('b', 4);

    public static readonly Guid Rate1 = Id('c', 1);
    public static readonly Guid Rate2 = Id('c', 2);
    public static readonly Guid Rate3 = Id('c', 3);

    public static readonly Guid UserAdmin = Id('9', 1);
    public static readonly Guid UserEmployee = Id('9', 2);

    // Argon2id fijo (m=65536,t=3,p=1). Contraseñas de desarrollo: Admin123! / Employee123!
    private const string AdminPasswordHash =
        "argon2id$v=19$m=65536,t=3,p=1$obLD1OX2BxgpOktcbX6PkA==$VjW/i5/wwFkH7E2vJn5IIDrt7IpMbv/JeJVCs1yvAK8=";
    private const string EmployeePasswordHash =
        "argon2id$v=19$m=65536,t=3,p=1$CRgnNkVUY3KBkKGyw9Tl9g==$kKYV7Cz8cxVr1GoxSzohjTEumvnsRPRpY0YKY5Dtnu8=";

    /// <summary>Usuarios de sistema (Admin y Employee) con contraseñas hasheadas Argon2id.</summary>
    public static object[] Users =>
    [
        User(UserAdmin, "admin@taxiadmin.local", AdminPasswordHash, SystemRole.Admin),
        User(UserEmployee, "employee@taxiadmin.local", EmployeePasswordHash, SystemRole.Employee)
    ];

    // Tasas oficiales de ejemplo; las usan un pago en bolívares y un gasto en bolívares sembrados.
    public static object[] ExchangeRates =>
    [
        Rate(Rate1, new DateOnly(2026, 10, 28), 480.5000m),
        Rate(Rate2, new DateOnly(2026, 11, 20), 495.0000m),
        Rate(Rate3, new DateOnly(2026, 11, 30), 505.2500m)
    ];

    // Dos socios, un socio-conductor y dos conductores; uno de ellos con el certificado médico vencido.
    public static object[] People =>
    [
        Person(Person1, "V-12345678", "Carlos Mendoza", "0414-1112233", PersonRole.Partner),
        Person(Person2, "V-14567890", "Luis Rojas", "0424-2223344", PersonRole.Both,
            "N-2024-0002", "4ta", new DateOnly(2028, 3, 15), new DateOnly(2027, 6, 30)),
        Person(Person3, "V-16789012", "José Pérez", "0412-3334455", PersonRole.Driver,
            "N-2023-0310", "3ra", new DateOnly(2027, 9, 20), new DateOnly(2027, 2, 10)),
        Person(Person4, "V-11223344", "Ana Contreras", "0416-4445566", PersonRole.Partner),
        Person(Person5, "V-18901234", "Pedro Sánchez", "0426-5556677", PersonRole.Driver,
            "N-2022-0875", "3ra", new DateOnly(2027, 1, 10), new DateOnly(2026, 10, 15))
    ];

    // Cuatro unidades en distintos estados, para ejercitar el flujo de estados y las alertas de vencimiento.
    public static object[] Vehicles =>
    [
        Vehicle(Vehicle1, "001", "A12BC3D", "Toyota", "Corolla", 2018, "Blanco", "9BR53ZEC4J4000011", "2ZR1234501",
            OperationalStatus.Active, null, new DateOnly(2027, 5, 31), Person1),
        Vehicle(Vehicle2, "002", "A45EF6G", "Chevrolet", "Aveo", 2016, "Blanco", "8AGSA1953GR000022", "L2A5678902",
            OperationalStatus.Active, null, new DateOnly(2027, 2, 28), Person2),
        Vehicle(Vehicle3, "003", "A78HI9J", "Ford", "Fiesta", 2015, "Blanco", "9BFZF55P0F8000033", "SJ0P3456703",
            OperationalStatus.UnderMaintenance, null, new DateOnly(2026, 12, 10), Person4),
        Vehicle(Vehicle4, "004", "A01KL2M", "Hyundai", "Accent", 2014, "Blanco", "KMHCT41CAEU000044", "G4FA7890104",
            OperationalStatus.Suspended, "Morosidad", new DateOnly(2026, 11, 15), Person1)
    ];

    // Dos asignaciones abiertas (una por unidad y por conductor) y una cerrada como historial.
    public static object[] VehicleAssignments =>
    [
        Assignment(Id('d', 1), Vehicle1, Person3, Utc(2026, 9, 1, 8), null, "Turno completo"),
        Assignment(Id('d', 2), Vehicle2, Person2, Utc(2026, 10, 1, 8), null, "El propietario conduce su propia unidad"),
        Assignment(Id('d', 3), Vehicle1, Person5, Utc(2026, 3, 1, 8), Utc(2026, 8, 31, 18), "Asignación anterior")
    ];

    // La unidad 004 acumula tres cuotas vencidas, por eso está suspendida por morosidad.
    // El pago en VES usa la tasa del 28/10: 9610.00 Bs / 480.5000 = 20.00 USD.
    public static object[] Fees =>
    [
        Fee(Id('e', 1), Vehicle1, Person1, FeeConcept.SeatFee, null, "2026-10", 20m,
            new DateOnly(2026, 10, 10), FeeStatus.Paid,
            Utc(2026, 10, 5), Currency.USD, 20m, null, 1m, 20m, PaymentMethod.Cash, "EF-0001", "R-000001"),
        Fee(Id('e', 2), Vehicle1, Person1, FeeConcept.SeatFee, null, "2026-11", 20m,
            new DateOnly(2026, 12, 5), FeeStatus.Pending),
        Fee(Id('e', 3), Vehicle2, Person2, FeeConcept.SeatFee, null, "2026-10", 20m,
            new DateOnly(2026, 10, 10), FeeStatus.Paid,
            Utc(2026, 10, 28), Currency.VES, 9610.00m, Rate1, 480.5000m, 20m, PaymentMethod.MobilePayment, "MP-558812", "R-000002"),
        Fee(Id('e', 4), Vehicle2, Person2, FeeConcept.SeatFee, null, "2026-11", 20m,
            new DateOnly(2026, 11, 15), FeeStatus.Overdue),
        Fee(Id('e', 5), Vehicle3, Person4, FeeConcept.SeatFee, null, "2026-11", 20m,
            new DateOnly(2026, 12, 5), FeeStatus.Pending),
        Fee(Id('e', 6), Vehicle4, Person1, FeeConcept.SeatFee, null, "2026-08", 20m,
            new DateOnly(2026, 8, 10), FeeStatus.Overdue),
        Fee(Id('e', 7), Vehicle4, Person1, FeeConcept.SeatFee, null, "2026-09", 20m,
            new DateOnly(2026, 9, 10), FeeStatus.Overdue),
        Fee(Id('e', 8), Vehicle4, Person1, FeeConcept.SeatFee, null, "2026-10", 20m,
            new DateOnly(2026, 10, 10), FeeStatus.Overdue),
        Fee(Id('e', 9), Vehicle4, Person1, FeeConcept.SeatFee, null, "2026-11", 20m,
            new DateOnly(2026, 12, 5), FeeStatus.Pending),
        Fee(Id('e', 10), Vehicle1, Person1, FeeConcept.SolidarityAid, "Ayuda a J. Pérez por accidente", "2026-11", 5m,
            new DateOnly(2026, 12, 15), FeeStatus.Pending)
    ];

    // El gasto en VES usa la tasa del 20/11: 24750.00 Bs / 495.0000 = 50.00 USD.
    public static object[] OperatingExpenses =>
    [
        Expense(Id('f', 1), "CMP-0001", ExpenseCategory.Utilities, Utc(2026, 11, 5, 10), "Pago de electricidad de la oficina",
            PaymentMethod.Cash, Currency.USD, 40m, null, 1m, 40m, "FAC-1021"),
        Expense(Id('f', 2), "CMP-0002", ExpenseCategory.Stationery, Utc(2026, 11, 20, 10), "Resmas de papel y talonarios de recibos",
            PaymentMethod.Transfer, Currency.VES, 24750.00m, Rate2, 495.0000m, 50m, "TR-778120"),
        Expense(Id('f', 3), "CMP-0003", ExpenseCategory.AdministrativeFees, Utc(2026, 11, 25, 10), "Honorarios del contador de noviembre",
            PaymentMethod.Transfer, Currency.USD, 100m, null, 1m, 100m, "TR-778455")
    ];

    // Los métodos auxiliares devuelven siempre el mismo tipo anónimo por entidad, como exige HasData.
    private static object User(Guid id, string email, string passwordHash, SystemRole role) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        Email = email,
        PasswordHash = passwordHash,
        Role = role,
        FailedLoginAttempts = 0,
        LockoutEndUtc = (DateTime?)null
    };

    private static object Rate(Guid id, DateOnly date, decimal bsPerUsd) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        Date = date,
        BsPerUsd = bsPerUsd,
        Source = "BCV"
    };

    private static object Person(
        Guid id,
        string idNumber,
        string fullName,
        string phone,
        PersonRole role,
        string? licenseNumber = null,
        string? licenseGrade = null,
        DateOnly? licenseExpiry = null,
        DateOnly? medicalCertificateExpiry = null) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        IdNumber = idNumber,
        FullName = fullName,
        Phone = phone,
        Role = role,
        PhotoUrl = (string?)null,
        LicenseNumber = licenseNumber,
        LicenseGrade = licenseGrade,
        LicenseExpiry = licenseExpiry,
        MedicalCertificateExpiry = medicalCertificateExpiry
    };

    private static object Vehicle(
        Guid id,
        string controlNumber,
        string plate,
        string brand,
        string model,
        int year,
        string color,
        string bodySerial,
        string engineSerial,
        OperationalStatus status,
        string? statusReason,
        DateOnly insuranceExpiry,
        Guid ownerId) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        ControlNumber = controlNumber,
        Plate = plate,
        Brand = brand,
        Model = model,
        Year = year,
        Color = color,
        BodySerial = bodySerial,
        EngineSerial = engineSerial,
        OperationalStatus = status,
        StatusReason = statusReason,
        InsuranceExpiry = insuranceExpiry,
        OwnerId = ownerId
    };

    private static object Assignment(
        Guid id,
        Guid vehicleId,
        Guid driverId,
        DateTime start,
        DateTime? end,
        string? notes) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        VehicleId = vehicleId,
        DriverId = driverId,
        StartDateUtc = start,
        EndDateUtc = end,
        Notes = notes
    };

    private static object Fee(
        Guid id,
        Guid vehicleId,
        Guid responsibleId,
        FeeConcept concept,
        string? reason,
        string period,
        decimal expectedAmount,
        DateOnly dueDate,
        FeeStatus status,
        DateTime? paidAt = null,
        Currency? paymentCurrency = null,
        decimal? amountPaid = null,
        Guid? exchangeRateId = null,
        decimal? appliedRate = null,
        decimal? usdEquivalent = null,
        PaymentMethod? paymentMethod = null,
        string? paymentReference = null,
        string? receiptNumber = null) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        VehicleId = vehicleId,
        ResponsibleId = responsibleId,
        Concept = concept,
        Reason = reason,
        Period = period,
        ExpectedAmountUsd = expectedAmount,
        DueDate = dueDate,
        OriginalDueDate = dueDate,
        ExtensionCount = 0,
        LastExtensionReason = (string?)null,
        Status = status,
        PaidAtUtc = paidAt,
        PaymentCurrency = paymentCurrency,
        AmountPaid = amountPaid,
        ExchangeRateId = exchangeRateId,
        AppliedRate = appliedRate,
        UsdEquivalentAmount = usdEquivalent,
        PaymentMethod = paymentMethod,
        PaymentReference = paymentReference,
        ReceiptNumber = receiptNumber,
        CancellationReason = (string?)null,
        CancelledAtUtc = (DateTime?)null
    };

    private static object Expense(
        Guid id,
        string voucherNumber,
        ExpenseCategory category,
        DateTime date,
        string description,
        PaymentMethod paymentMethod,
        Currency currency,
        decimal originalAmount,
        Guid? exchangeRateId,
        decimal appliedRate,
        decimal usdEquivalent,
        string supportReference) => new
    {
        Id = id,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate,
        IsDeleted = false,
        VoucherNumber = voucherNumber,
        Category = category,
        ExpenseDateUtc = date,
        Description = description,
        PaymentMethod = paymentMethod,
        Currency = currency,
        OriginalAmount = originalAmount,
        ExchangeRateId = exchangeRateId,
        AppliedRate = appliedRate,
        UsdEquivalentAmount = usdEquivalent,
        SupportReference = supportReference,
        Status = ExpenseStatus.Registered,
        CancellationReason = (string?)null
    };
}
