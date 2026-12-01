using TaxiAdmin.Domain.Interfaces;

namespace TaxiAdmin.Infrastructure.Persistence;

public class DatabaseConnectionChecker : IConnectionChecker
{
    private readonly TaxiAdminDbContext _context;

    public DatabaseConnectionChecker(TaxiAdminDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default) =>
        _context.Database.CanConnectAsync(cancellationToken);
}
