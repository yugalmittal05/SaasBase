using SaasBase.Tenancy.Providers;
using SaasBase.Tenancy.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SaasBase.Tenancy.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver resolver,
        TenantProvider provider)
    {
        var tenantId = resolver.ResolveTenantId(context);

        if (tenantId.HasValue)
            provider.SetTenant(tenantId.Value);

        await _next(context);
    }
}
