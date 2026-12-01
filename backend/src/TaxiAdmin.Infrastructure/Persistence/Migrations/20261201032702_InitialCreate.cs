using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaxiAdmin.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "drivers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    full_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    license_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drivers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "taxis",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    plate = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    driver_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_taxis", x => x.id);
                    table.CheckConstraint("ck_taxis_status", "status IN ('Available', 'Busy', 'Offline')");
                    table.CheckConstraint("ck_taxis_year", "year BETWEEN 1990 AND 2100");
                    table.ForeignKey(
                        name: "fk_taxis_drivers_driver_id",
                        column: x => x.driver_id,
                        principalTable: "drivers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "trips",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    origin = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    destination = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    distance_km = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    fare = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    requested_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    taxi_id = table.Column<Guid>(type: "uuid", nullable: false),
                    driver_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_trips", x => x.id);
                    table.CheckConstraint("ck_trips_completed_at", "completed_at IS NULL OR completed_at >= requested_at");
                    table.CheckConstraint("ck_trips_distance_km", "distance_km >= 0");
                    table.CheckConstraint("ck_trips_fare", "fare >= 0");
                    table.CheckConstraint("ck_trips_status", "status IN ('Requested', 'InProgress', 'Completed', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_trips_drivers_driver_id",
                        column: x => x.driver_id,
                        principalTable: "drivers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_trips_taxis_taxi_id",
                        column: x => x.taxi_id,
                        principalTable: "taxis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "drivers",
                columns: new[] { "id", "created_at", "full_name", "is_active", "license_number", "phone_number" },
                values: new object[,]
                {
                    { new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Juan Pérez", true, "LIC-0001", "+57 300 111 2233" },
                    { new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c02"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "María López", true, "LIC-0002", "+57 301 444 5566" },
                    { new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c03"), new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Carlos Gómez", false, "LIC-0003", "+57 302 777 8899" }
                });

            migrationBuilder.InsertData(
                table: "taxis",
                columns: new[] { "id", "brand", "created_at", "driver_id", "model", "plate", "status", "year" },
                values: new object[,]
                {
                    { new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a04"), "Renault", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, "Logan", "GHI-012", "Offline", 2019 },
                    { new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a01"), "Hyundai", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), "Accent", "ABC-123", "Available", 2022 },
                    { new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a02"), "Kia", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c02"), "Picanto", "XYZ-789", "Busy", 2023 },
                    { new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a03"), "Chevrolet", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), "Spark", "DEF-456", "Available", 2020 }
                });

            migrationBuilder.InsertData(
                table: "trips",
                columns: new[] { "id", "completed_at", "destination", "distance_km", "driver_id", "fare", "origin", "requested_at", "status", "taxi_id" },
                values: new object[,]
                {
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e01"), new DateTime(2026, 11, 1, 9, 30, 0, 0, DateTimeKind.Utc), "Aeropuerto", 12.50m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), 38000m, "Centro Histórico", new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Completed", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a01") },
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e02"), new DateTime(2026, 11, 1, 11, 18, 0, 0, DateTimeKind.Utc), "Manga", 6.20m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), 15000m, "Bocagrande", new DateTime(2026, 11, 1, 11, 0, 0, 0, DateTimeKind.Utc), "Completed", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a01") },
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e03"), null, "Castillo Grande", 15.80m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c02"), 42000m, "Terminal de Transportes", new DateTime(2026, 11, 1, 13, 0, 0, 0, DateTimeKind.Utc), "InProgress", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a02") },
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e04"), new DateTime(2026, 11, 1, 10, 12, 0, 0, DateTimeKind.Utc), "Crespo", 4.10m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c02"), 11000m, "Getsemaní", new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Completed", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a02") },
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e05"), null, "Pie de la Popa", 7.30m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), 17000m, "El Laguito", new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Cancelled", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a03") },
                    { new Guid("c1e2d3f4-5a6b-4c7d-8e9f-0a1b2c3d4e06"), null, "Centro Histórico", 3.40m, new Guid("8f6b1c2e-4b8a-4c71-9a0e-1d2f3a4b5c01"), 9000m, "Marbella", new DateTime(2026, 11, 1, 14, 0, 0, 0, DateTimeKind.Utc), "Requested", new Guid("3a7d9e10-2c5f-4e8b-b1a6-7c8d9e0f1a03") }
                });

            migrationBuilder.CreateIndex(
                name: "ix_drivers_is_active",
                table: "drivers",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ux_drivers_license_number",
                table: "drivers",
                column: "license_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_taxis_driver_id",
                table: "taxis",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "ix_taxis_status",
                table: "taxis",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_taxis_plate",
                table: "taxis",
                column: "plate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_trips_driver_id_status",
                table: "trips",
                columns: new[] { "driver_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_trips_status_requested_at",
                table: "trips",
                columns: new[] { "status", "requested_at" });

            migrationBuilder.CreateIndex(
                name: "ix_trips_taxi_id_requested_at",
                table: "trips",
                columns: new[] { "taxi_id", "requested_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "trips");

            migrationBuilder.DropTable(
                name: "taxis");

            migrationBuilder.DropTable(
                name: "drivers");
        }
    }
}
