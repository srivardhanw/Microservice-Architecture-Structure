using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        //TO DO: Add services to IoC container
        // Infrastructure service often include data access, caching, and other low level components.
        return services;
    }
}

