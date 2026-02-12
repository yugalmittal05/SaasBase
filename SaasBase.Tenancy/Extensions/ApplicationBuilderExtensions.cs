using Microsoft.AspNetCore.Builder;
using SaasBase.Tenancy.Middleware;

namespace SaasBase.Tenancy.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSaasTenancy(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TenantMiddleware>();
    }
}
