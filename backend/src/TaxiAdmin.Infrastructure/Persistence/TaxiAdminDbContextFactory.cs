using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaxiAdmin.Infrastructure.Persistence;

public class TaxiAdminDbContextFactory : IDesignTimeDbContextFactory<TaxiAdminDbContext>
{
    private const string LocalConnectionString =
        "Host=localhost;Port=54322;Database=postgres;Username=postgres;Password=postgres";

    public TaxiAdminDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        var options = new DbContextOptionsBuilder<TaxiAdminDbContext>()
            .UseNpgsql(string.IsNullOrWhiteSpace(connectionString) ? LocalConnectionString : connectionString)
            .Options;

        return new TaxiAdminDbContext(options);
    }
}
