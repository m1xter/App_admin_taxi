using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Infrastructure.Persistence;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <summary>Crea la tabla Users con seed Admin/Employee (Argon2id) y campos de lockout.</summary>
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261210000000_AddUsers")]
    public class AddUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FailedLoginAttempts = table.Column<int>(type: "integer", nullable: false),
                    LockoutEndUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role",
                table: "Users",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "UX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[]
                {
                    "Id", "CreatedAt", "Email", "FailedLoginAttempts", "IsDeleted", "LockoutEndUtc",
                    "PasswordHash", "Role", "UpdatedAt"
                },
                values: new object[,]
                {
                    {
                        new Guid("90000000-0000-0000-0000-000000000001"),
                        new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc),
                        "admin@taxiadmin.local",
                        0,
                        false,
                        null,
                        "argon2id$v=19$m=65536,t=3,p=1$obLD1OX2BxgpOktcbX6PkA==$VjW/i5/wwFkH7E2vJn5IIDrt7IpMbv/JeJVCs1yvAK8=",
                        "Admin",
                        new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc)
                    },
                    {
                        new Guid("90000000-0000-0000-0000-000000000002"),
                        new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc),
                        "employee@taxiadmin.local",
                        0,
                        false,
                        null,
                        "argon2id$v=19$m=65536,t=3,p=1$CRgnNkVUY3KBkKGyw9Tl9g==$kKYV7Cz8cxVr1GoxSzohjTEumvnsRPRpY0YKY5Dtnu8=",
                        "Employee",
                        new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc)
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Users");
        }
    }
}
