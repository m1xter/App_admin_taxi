using Microsoft.Extensions.DependencyInjection;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Application.Services;

namespace TaxiAdmin.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaxiService, TaxiService>();
        services.AddScoped<IDriverService, DriverService>();
        services.AddScoped<ITripService, TripService>();
        services.AddScoped<IHealthService, HealthService>();
        return services;
    }
}
