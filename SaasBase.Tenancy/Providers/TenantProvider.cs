using SaasBase.Core.Interfaces;
using System;

namespace SaasBase.Tenancy.Providers;

public class TenantProvider : ITenantProvider
{
    public Guid? TenantId { get; private set; }

    public void SetTenant(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
