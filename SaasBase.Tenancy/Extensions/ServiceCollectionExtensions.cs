using Microsoft.Extensions.DependencyInjection;
using SaasBase.Tenancy.Providers;
using SaasBase.Tenancy.Services;

namespace SaasBase.Tenancy.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSaasTenancy(this IServiceCollection services)
    {
        services.AddScoped<TenantProvider>();
        services.AddScoped<ITenantResolver, HeaderTenantResolver>();

        return services;
    }
}
