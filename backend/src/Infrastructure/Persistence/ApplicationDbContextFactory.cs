using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence;

/// <summary>
/// Fábrica usada solo en tiempo de diseño por las herramientas de EF Core (dotnet ef migrations / database update).
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    // Cadena de conexión local por defecto, correspondiente al servicio "db" de docker-compose.
    private const string LocalConnectionString =
        "Host=localhost;Port=5432;Database=taxiadmin;Username=postgres;Password=postgres";

    /// <summary>Crea el contexto tomando la cadena de la variable de entorno o, en su defecto, la local.</summary>
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(string.IsNullOrWhiteSpace(connectionString) ? LocalConnectionString : connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
