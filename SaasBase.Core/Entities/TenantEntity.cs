using System;

namespace SaasBase.Core.Entities;

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}

