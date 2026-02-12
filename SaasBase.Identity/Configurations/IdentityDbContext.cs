using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SaasBase.Identity.Entities;
using System;

namespace SaasBase.Identity.Configurations;

public class SaasIdentityDbContext
    : IdentityDbContext<AppUser, AppRole, Guid>
{
    public SaasIdentityDbContext(DbContextOptions<SaasIdentityDbContext> options)
        : base(options)
    {
    }
}
