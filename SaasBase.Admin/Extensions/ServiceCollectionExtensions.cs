using Microsoft.Extensions.DependencyInjection;
using SaasBase.Admin.Services;

namespace SaasBase.Admin.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSaasAdmin(this IServiceCollection services)
    {
        services.AddScoped<ITenantAdminService, TenantAdminService>();

        return services;
    }
}
