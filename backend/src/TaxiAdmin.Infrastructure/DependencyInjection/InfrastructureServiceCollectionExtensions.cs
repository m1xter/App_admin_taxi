using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Interfaces;
using TaxiAdmin.Infrastructure.Persistence;
using TaxiAdmin.Infrastructure.Persistence.Repositories;

namespace TaxiAdmin.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    private const string ConnectionStringName = "DefaultConnection";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set 'ConnectionStrings:{ConnectionStringName}' or the 'ConnectionStrings__{ConnectionStringName}' environment variable.");
        }

        services.AddDbContext<TaxiAdminDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(TaxiAdminDbContext).Assembly.FullName);
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<TaxiAdminDbContext>());
        services.AddScoped<ITaxiRepository, TaxiRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<ITripRepository, TripRepository>();
        services.AddScoped<IConnectionChecker, DatabaseConnectionChecker>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TaxiAdminDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
