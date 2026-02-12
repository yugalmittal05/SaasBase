using System;

namespace SaasBase.Core.Interfaces;

public interface ITenantProvider
{
    Guid? TenantId { get; }
}

