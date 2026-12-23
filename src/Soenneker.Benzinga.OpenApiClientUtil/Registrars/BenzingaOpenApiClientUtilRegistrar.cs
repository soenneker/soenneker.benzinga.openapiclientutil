using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Benzinga.HttpClients.Registrars;
using Soenneker.Benzinga.OpenApiClientUtil.Abstract;

namespace Soenneker.Benzinga.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class BenzingaOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="BenzingaOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddBenzingaOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddBenzingaOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IBenzingaOpenApiClientUtil, BenzingaOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="BenzingaOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddBenzingaOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddBenzingaOpenApiHttpClientAsSingleton()
                .TryAddScoped<IBenzingaOpenApiClientUtil, BenzingaOpenApiClientUtil>();

        return services;
    }
}
