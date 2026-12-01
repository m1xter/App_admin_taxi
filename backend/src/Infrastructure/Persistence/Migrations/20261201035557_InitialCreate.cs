using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExchangeRates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    BsPerUsd = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExchangeRates", x => x.Id);
                    table.CheckConstraint("CK_ExchangeRates_BsPerUsd", "\"BsPerUsd\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PhotoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LicenseNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    LicenseGrade = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    LicenseExpiry = table.Column<DateOnly>(type: "date", nullable: true),
                    MedicalCertificateExpiry = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                    table.CheckConstraint("CK_People_DriverData", "\"Role\" = 'Partner' OR (\"LicenseNumber\" IS NOT NULL AND \"LicenseGrade\" IS NOT NULL AND \"LicenseExpiry\" IS NOT NULL AND \"MedicalCertificateExpiry\" IS NOT NULL)");
                });

            migrationBuilder.CreateTable(
                name: "OperatingExpenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VoucherNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ExpenseDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PaymentMethod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Currency = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    OriginalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ExchangeRateId = table.Column<Guid>(type: "uuid", nullable: true),
                    AppliedRate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    UsdEquivalentAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SupportReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CancellationReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperatingExpenses", x => x.Id);
                    table.CheckConstraint("CK_OperatingExpenses_Amount", "\"OriginalAmount\" > 0");
                    table.CheckConstraint("CK_OperatingExpenses_Rate", "\"AppliedRate\" > 0");
                    table.ForeignKey(
                        name: "FK_OperatingExpenses_ExchangeRates_ExchangeRateId",
                        column: x => x.ExchangeRateId,
                        principalTable: "ExchangeRates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ControlNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Plate = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Color = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    BodySerial = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EngineSerial = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OperationalStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StatusReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    InsuranceExpiry = table.Column<DateOnly>(type: "date", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.CheckConstraint("CK_Vehicles_Year", "\"Year\" BETWEEN 1950 AND 2100");
                    table.ForeignKey(
                        name: "FK_Vehicles_People_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponsibleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Concept = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Period = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    ExpectedAmountUsd = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OriginalDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExtensionCount = table.Column<int>(type: "integer", nullable: false),
                    LastExtensionReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PaidAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PaymentCurrency = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    AmountPaid = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ExchangeRateId = table.Column<Guid>(type: "uuid", nullable: true),
                    AppliedRate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    UsdEquivalentAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    PaymentMethod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PaymentReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReceiptNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    CancellationReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CancelledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fees", x => x.Id);
                    table.CheckConstraint("CK_Fees_DueDate", "\"DueDate\" >= \"OriginalDueDate\"");
                    table.CheckConstraint("CK_Fees_ExpectedAmount", "\"ExpectedAmountUsd\" > 0");
                    table.CheckConstraint("CK_Fees_OneOffReason", "\"Concept\" = 'SeatFee' OR \"Reason\" IS NOT NULL");
                    table.CheckConstraint("CK_Fees_Period", "\"Period\" ~ '^[0-9]{4}-(0[1-9]|1[0-2])$'");
                    table.ForeignKey(
                        name: "FK_Fees_ExchangeRates_ExchangeRateId",
                        column: x => x.ExchangeRateId,
                        principalTable: "ExchangeRates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fees_People_ResponsibleId",
                        column: x => x.ResponsibleId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fees_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uuid", nullable: false),
                    DriverId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleAssignments", x => x.Id);
                    table.CheckConstraint("CK_VehicleAssignments_Dates", "\"EndDateUtc\" IS NULL OR \"EndDateUtc\" >= \"StartDateUtc\"");
                    table.ForeignKey(
                        name: "FK_VehicleAssignments_People_DriverId",
                        column: x => x.DriverId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleAssignments_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ExchangeRates",
                columns: new[] { "Id", "BsPerUsd", "CreatedAt", "Date", "IsDeleted", "Source", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("c0000000-0000-0000-0000-000000000001"), 480.5000m, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 10, 28), false, "BCV", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c0000000-0000-0000-0000-000000000002"), 495.0000m, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 11, 20), false, "BCV", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("c0000000-0000-0000-0000-000000000003"), 505.2500m, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 11, 30), false, "BCV", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "OperatingExpenses",
                columns: new[] { "Id", "AppliedRate", "CancellationReason", "Category", "CreatedAt", "Currency", "Description", "ExchangeRateId", "ExpenseDateUtc", "IsDeleted", "OriginalAmount", "PaymentMethod", "Status", "SupportReference", "UpdatedAt", "UsdEquivalentAmount", "VoucherNumber" },
                values: new object[,]
                {
                    { new Guid("f0000000-0000-0000-0000-000000000001"), 1m, null, "Utilities", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "USD", "Pago de electricidad de la oficina", null, new DateTime(2026, 11, 5, 10, 0, 0, 0, DateTimeKind.Utc), false, 40m, "Cash", "Registered", "FAC-1021", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 40m, "CMP-0001" },
                    { new Guid("f0000000-0000-0000-0000-000000000003"), 1m, null, "AdministrativeFees", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "USD", "Honorarios del contador de noviembre", null, new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), false, 100m, "Transfer", "Registered", "TR-778455", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 100m, "CMP-0003" }
                });

            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "Id", "CreatedAt", "FullName", "IdNumber", "IsDeleted", "LicenseExpiry", "LicenseGrade", "LicenseNumber", "MedicalCertificateExpiry", "Phone", "PhotoUrl", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("a0000000-0000-0000-0000-000000000001"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Carlos Mendoza", "V-12345678", false, null, null, null, null, "0414-1112233", null, "Partner", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000002"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Luis Rojas", "V-14567890", false, new DateOnly(2028, 3, 15), "4ta", "N-2024-0002", new DateOnly(2027, 6, 30), "0424-2223344", null, "Both", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000003"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "José Pérez", "V-16789012", false, new DateOnly(2027, 9, 20), "3ra", "N-2023-0310", new DateOnly(2027, 2, 10), "0412-3334455", null, "Driver", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000004"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Ana Contreras", "V-11223344", false, null, null, null, null, "0416-4445566", null, "Partner", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a0000000-0000-0000-0000-000000000005"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Pedro Sánchez", "V-18901234", false, new DateOnly(2027, 1, 10), "3ra", "N-2022-0875", new DateOnly(2026, 10, 15), "0426-5556677", null, "Driver", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "OperatingExpenses",
                columns: new[] { "Id", "AppliedRate", "CancellationReason", "Category", "CreatedAt", "Currency", "Description", "ExchangeRateId", "ExpenseDateUtc", "IsDeleted", "OriginalAmount", "PaymentMethod", "Status", "SupportReference", "UpdatedAt", "UsdEquivalentAmount", "VoucherNumber" },
                values: new object[] { new Guid("f0000000-0000-0000-0000-000000000002"), 495.0000m, null, "Stationery", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "VES", "Resmas de papel y talonarios de recibos", new Guid("c0000000-0000-0000-0000-000000000002"), new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), false, 24750.00m, "Transfer", "Registered", "TR-778120", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 50m, "CMP-0002" });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "BodySerial", "Brand", "Color", "ControlNumber", "CreatedAt", "EngineSerial", "InsuranceExpiry", "IsDeleted", "Model", "OperationalStatus", "OwnerId", "Plate", "StatusReason", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { new Guid("b0000000-0000-0000-0000-000000000001"), "9BR53ZEC4J4000011", "Toyota", "Blanco", "001", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "2ZR1234501", new DateOnly(2027, 5, 31), false, "Corolla", "Active", new Guid("a0000000-0000-0000-0000-000000000001"), "A12BC3D", null, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2018 },
                    { new Guid("b0000000-0000-0000-0000-000000000002"), "8AGSA1953GR000022", "Chevrolet", "Blanco", "002", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "L2A5678902", new DateOnly(2027, 2, 28), false, "Aveo", "Active", new Guid("a0000000-0000-0000-0000-000000000002"), "A45EF6G", null, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2016 },
                    { new Guid("b0000000-0000-0000-0000-000000000003"), "9BFZF55P0F8000033", "Ford", "Blanco", "003", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "SJ0P3456703", new DateOnly(2026, 12, 10), false, "Fiesta", "UnderMaintenance", new Guid("a0000000-0000-0000-0000-000000000004"), "A78HI9J", null, new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2015 },
                    { new Guid("b0000000-0000-0000-0000-000000000004"), "KMHCT41CAEU000044", "Hyundai", "Blanco", "004", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "G4FA7890104", new DateOnly(2026, 11, 15), false, "Accent", "Suspended", new Guid("a0000000-0000-0000-0000-000000000001"), "A01KL2M", "Morosidad", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2014 }
                });

            migrationBuilder.InsertData(
                table: "Fees",
                columns: new[] { "Id", "AmountPaid", "AppliedRate", "CancellationReason", "CancelledAtUtc", "Concept", "CreatedAt", "DueDate", "ExchangeRateId", "ExpectedAmountUsd", "ExtensionCount", "IsDeleted", "LastExtensionReason", "OriginalDueDate", "PaidAtUtc", "PaymentCurrency", "PaymentMethod", "PaymentReference", "Period", "Reason", "ReceiptNumber", "ResponsibleId", "Status", "UpdatedAt", "UsdEquivalentAmount", "VehicleId" },
                values: new object[,]
                {
                    { new Guid("e0000000-0000-0000-0000-000000000001"), 20m, 1m, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 10, 10), null, 20m, 0, false, null, new DateOnly(2026, 10, 10), new DateTime(2026, 10, 5, 12, 0, 0, 0, DateTimeKind.Utc), "USD", "Cash", "EF-0001", "2026-10", null, "R-000001", new Guid("a0000000-0000-0000-0000-000000000001"), "Paid", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 20m, new Guid("b0000000-0000-0000-0000-000000000001") },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 5), null, 20m, 0, false, null, new DateOnly(2026, 12, 5), null, null, null, null, "2026-11", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), "Pending", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000001") },
                    { new Guid("e0000000-0000-0000-0000-000000000003"), 9610.00m, 480.5000m, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 10, 10), new Guid("c0000000-0000-0000-0000-000000000001"), 20m, 0, false, null, new DateOnly(2026, 10, 10), new DateTime(2026, 10, 28, 12, 0, 0, 0, DateTimeKind.Utc), "VES", "MobilePayment", "MP-558812", "2026-10", null, "R-000002", new Guid("a0000000-0000-0000-0000-000000000002"), "Paid", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), 20m, new Guid("b0000000-0000-0000-0000-000000000002") },
                    { new Guid("e0000000-0000-0000-0000-000000000004"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 11, 15), null, 20m, 0, false, null, new DateOnly(2026, 11, 15), null, null, null, null, "2026-11", null, null, new Guid("a0000000-0000-0000-0000-000000000002"), "Overdue", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000002") },
                    { new Guid("e0000000-0000-0000-0000-000000000005"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 5), null, 20m, 0, false, null, new DateOnly(2026, 12, 5), null, null, null, null, "2026-11", null, null, new Guid("a0000000-0000-0000-0000-000000000004"), "Pending", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000003") },
                    { new Guid("e0000000-0000-0000-0000-000000000006"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 8, 10), null, 20m, 0, false, null, new DateOnly(2026, 8, 10), null, null, null, null, "2026-08", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), "Overdue", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000004") },
                    { new Guid("e0000000-0000-0000-0000-000000000007"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 9, 10), null, 20m, 0, false, null, new DateOnly(2026, 9, 10), null, null, null, null, "2026-09", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), "Overdue", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000004") },
                    { new Guid("e0000000-0000-0000-0000-000000000008"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 10, 10), null, 20m, 0, false, null, new DateOnly(2026, 10, 10), null, null, null, null, "2026-10", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), "Overdue", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000004") },
                    { new Guid("e0000000-0000-0000-0000-000000000009"), null, null, null, null, "SeatFee", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 5), null, 20m, 0, false, null, new DateOnly(2026, 12, 5), null, null, null, null, "2026-11", null, null, new Guid("a0000000-0000-0000-0000-000000000001"), "Pending", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000004") },
                    { new Guid("e0000000-0000-0000-0000-000000000010"), null, null, null, null, "SolidarityAid", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 15), null, 5m, 0, false, null, new DateOnly(2026, 12, 15), null, null, null, null, "2026-11", "Ayuda a J. Pérez por accidente", null, new Guid("a0000000-0000-0000-0000-000000000001"), "Pending", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, new Guid("b0000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "VehicleAssignments",
                columns: new[] { "Id", "CreatedAt", "DriverId", "EndDateUtc", "IsDeleted", "Notes", "StartDateUtc", "UpdatedAt", "VehicleId" },
                values: new object[,]
                {
                    { new Guid("d0000000-0000-0000-0000-000000000001"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000003"), null, false, "Turno completo", new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("b0000000-0000-0000-0000-000000000001") },
                    { new Guid("d0000000-0000-0000-0000-000000000002"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000002"), null, false, "El propietario conduce su propia unidad", new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("b0000000-0000-0000-0000-000000000002") },
                    { new Guid("d0000000-0000-0000-0000-000000000003"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("a0000000-0000-0000-0000-000000000005"), new DateTime(2026, 8, 31, 18, 0, 0, 0, DateTimeKind.Utc), false, "Asignación anterior", new DateTime(2026, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("b0000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.CreateIndex(
                name: "UX_ExchangeRates_Date",
                table: "ExchangeRates",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fees_ExchangeRateId",
                table: "Fees",
                column: "ExchangeRateId");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_ResponsibleId",
                table: "Fees",
                column: "ResponsibleId");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_Status_DueDate",
                table: "Fees",
                columns: new[] { "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Fees_Vehicle_Status",
                table: "Fees",
                columns: new[] { "VehicleId", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_Fees_ReceiptNumber",
                table: "Fees",
                column: "ReceiptNumber",
                unique: true,
                filter: "\"ReceiptNumber\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Fees_SeatFee_Vehicle_Period",
                table: "Fees",
                columns: new[] { "VehicleId", "Period" },
                unique: true,
                filter: "\"Concept\" = 'SeatFee'");

            migrationBuilder.CreateIndex(
                name: "IX_OperatingExpenses_Category_Date",
                table: "OperatingExpenses",
                columns: new[] { "Category", "ExpenseDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_OperatingExpenses_ExchangeRateId",
                table: "OperatingExpenses",
                column: "ExchangeRateId");

            migrationBuilder.CreateIndex(
                name: "IX_OperatingExpenses_Status_Date",
                table: "OperatingExpenses",
                columns: new[] { "Status", "ExpenseDateUtc" });

            migrationBuilder.CreateIndex(
                name: "UX_OperatingExpenses_VoucherNumber",
                table: "OperatingExpenses",
                column: "VoucherNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_People_Role",
                table: "People",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "UX_People_IdNumber",
                table: "People",
                column: "IdNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleAssignments_Vehicle_Start",
                table: "VehicleAssignments",
                columns: new[] { "VehicleId", "StartDateUtc" });

            migrationBuilder.CreateIndex(
                name: "UX_VehicleAssignments_OpenDriver",
                table: "VehicleAssignments",
                column: "DriverId",
                unique: true,
                filter: "\"EndDateUtc\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleAssignments_OpenVehicle",
                table: "VehicleAssignments",
                column: "VehicleId",
                unique: true,
                filter: "\"EndDateUtc\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_InsuranceExpiry",
                table: "Vehicles",
                column: "InsuranceExpiry");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OperationalStatus",
                table: "Vehicles",
                column: "OperationalStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OwnerId",
                table: "Vehicles",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_BodySerial",
                table: "Vehicles",
                column: "BodySerial",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_ControlNumber",
                table: "Vehicles",
                column: "ControlNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_EngineSerial",
                table: "Vehicles",
                column: "EngineSerial",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_Plate",
                table: "Vehicles",
                column: "Plate",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fees");

            migrationBuilder.DropTable(
                name: "OperatingExpenses");

            migrationBuilder.DropTable(
                name: "VehicleAssignments");

            migrationBuilder.DropTable(
                name: "ExchangeRates");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "People");
        }
    }
}
