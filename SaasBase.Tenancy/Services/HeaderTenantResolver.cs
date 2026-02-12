using System;
using Microsoft.AspNetCore.Http;

namespace SaasBase.Tenancy.Services;

public class HeaderTenantResolver : ITenantResolver
{
    public Guid? ResolveTenantId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var value)
            && Guid.TryParse(value, out var id))
        {
            return id;
        }

        return null;
    }
}
