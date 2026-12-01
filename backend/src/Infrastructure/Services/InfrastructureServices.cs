using Core.Application.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

/// <summary>Proveedor de la hora real del sistema.</summary>
public class SystemDateTimeProvider : IDateTimeProvider
{
    /// <inheritdoc />
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>Verifica la conexión con PostgreSQL a través del DbContext.</summary>
public class DatabaseConnectionChecker(ApplicationDbContext context) : IConnectionChecker
{
    /// <inheritdoc />
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default) =>
        context.Database.CanConnectAsync(cancellationToken);
}
