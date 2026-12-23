using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.QuiverQuantitative.HttpClients.Registrars;
using Soenneker.QuiverQuantitative.OpenApiClientUtil.Abstract;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class QuiverQuantitativeOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="QuiverQuantitativeOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddQuiverQuantitativeOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddQuiverQuantitativeOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IQuiverQuantitativeOpenApiClientUtil, QuiverQuantitativeOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="QuiverQuantitativeOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddQuiverQuantitativeOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddQuiverQuantitativeOpenApiHttpClientAsSingleton()
                .TryAddScoped<IQuiverQuantitativeOpenApiClientUtil, QuiverQuantitativeOpenApiClientUtil>();

        return services;
    }
}
