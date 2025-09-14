using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace eCommerce.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        //TO DO: Add services to IoC container
        // Infrastructure service often include data access, caching, and other low level components.
        return services;
    }
}

