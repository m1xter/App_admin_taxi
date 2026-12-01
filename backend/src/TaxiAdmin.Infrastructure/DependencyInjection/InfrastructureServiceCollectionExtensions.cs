using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaxiAdmin.Domain.Interfaces;
using TaxiAdmin.Infrastructure.Configuration;
using TaxiAdmin.Infrastructure.Persistence;

namespace TaxiAdmin.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SupabaseOptions>(options =>
        {
            configuration.GetSection(SupabaseOptions.SectionName).Bind(options);

            if (string.IsNullOrWhiteSpace(options.Url))
            {
                options.Url = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(options.Key))
            {
                options.Key = Environment.GetEnvironmentVariable("SUPABASE_SERVICE_ROLE_KEY")
                    ?? Environment.GetEnvironmentVariable("SUPABASE_KEY")
                    ?? string.Empty;
            }
        });

        services.AddSingleton<SupabaseClientFactory>();
        services.AddScoped<ITaxiRepository, SupabaseTaxiRepository>();
        services.AddScoped<IConnectionChecker, SupabaseConnectionChecker>();

        return services;
    }
}
