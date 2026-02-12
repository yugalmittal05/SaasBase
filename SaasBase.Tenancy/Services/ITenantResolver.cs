using System;
using Microsoft.AspNetCore.Http;

namespace SaasBase.Tenancy.Services;

public interface ITenantResolver
{
    Guid? ResolveTenantId(HttpContext context);
}
