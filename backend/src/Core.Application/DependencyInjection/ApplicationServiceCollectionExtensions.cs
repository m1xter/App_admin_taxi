using Core.Application.Interfaces;
using Core.Application.Services;
using Core.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application.DependencyInjection;

/// <summary>Registro de los servicios de la capa de aplicación.</summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>Registra los casos de uso y los validadores FluentValidation.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IHealthService, HealthService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }
}
