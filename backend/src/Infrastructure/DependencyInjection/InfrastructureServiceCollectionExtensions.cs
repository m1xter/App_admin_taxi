using Core.Application.Interfaces;
using Core.Application.Interfaces.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

/// <summary>Registro de los servicios de la capa de infraestructura.</summary>
public static class InfrastructureServiceCollectionExtensions
{
    private const string ConnectionStringName = "DefaultConnection";

    /// <summary>
    /// Registra el DbContext de PostgreSQL, los repositorios y los servicios de infraestructura.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si no hay cadena de conexión configurada.</exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"No hay cadena de conexión configurada. Defina 'ConnectionStrings:{ConnectionStringName}' " +
                $"o la variable de entorno 'ConnectionStrings__{ConnectionStringName}'.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                // Las migraciones viven en este mismo ensamblado.
                npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);

                // Reintenta ante fallos transitorios de conexión.
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        // El reloj es Singleton porque no tiene estado; el resto es Scoped (uno por solicitud).
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // La unidad de trabajo es el propio DbContext, para compartir una sola instancia por solicitud.
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IFeeRepository, FeeRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IConnectionChecker, DatabaseConnectionChecker>();
        services.AddJwtInfrastructure(configuration);

        return services;
    }

    /// <summary>Aplica las migraciones pendientes (esquema y datos iniciales) a la base de datos.</summary>
    public static async Task MigrateDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
