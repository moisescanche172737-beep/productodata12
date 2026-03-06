using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;

namespace UTM_Market.Infrastructure;

/// <summary>
/// Extension methods for setting up infrastructure services in an <see cref="IServiceCollection"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure and validate database options
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register the connection factory as a singleton
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Register repositories
        services.AddScoped<IProductRepository, Repositories.ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, Repositories.SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, Repositories.CustomerRepositoryImpl>();

        return services;
    }
}
