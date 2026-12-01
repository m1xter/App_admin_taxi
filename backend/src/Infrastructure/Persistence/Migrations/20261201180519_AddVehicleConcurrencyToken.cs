using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Registra en el modelo el token de concurrencia optimista de las unidades. Se mapea a xmin, una columna
    /// de sistema de PostgreSQL que ya existe en toda tabla, por lo que el proveedor no genera SQL: esta
    /// migración solo actualiza el historial y el modelo de EF Core.
    /// </summary>
    public partial class AddVehicleConcurrencyToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Vehicles",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Vehicles");
        }
    }
}
