using Microsoft.AspNetCore.Identity;
using System;

namespace SaasBase.Identity.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string? FullName { get; set; }

    // added now, used later in Tenancy step
    public Guid? TenantId { get; set; }
}
