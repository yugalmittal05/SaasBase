using Microsoft.EntityFrameworkCore;
using SaasBase.Identity.Entities;
using SaasBase.Tenancy.Entities;
using SaasBase.Notifications.Entities;

namespace SaasBase.Template.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Notification> Notifications => Set<Notification>();
}
