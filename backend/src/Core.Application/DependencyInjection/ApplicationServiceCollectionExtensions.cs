using Core.Application.Interfaces;
using Core.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application.DependencyInjection;

/// <summary>Registro de los servicios de la capa de aplicación.</summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>Registra los casos de uso con ciclo de vida Scoped (uno por solicitud HTTP).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IHealthService, HealthService>();
        return services;
    }
}
