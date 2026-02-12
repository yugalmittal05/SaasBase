using Microsoft.EntityFrameworkCore;
using SaasBase.Tenancy.Entities;

namespace SaasBase.Admin.Services;

public class TenantAdminService : ITenantAdminService
{
    private readonly DbContext _db;

    public TenantAdminService(DbContext db)
    {
        _db = db;
    }

    public async Task<List<Tenant>> GetAllAsync()
        => await _db.Set<Tenant>().ToListAsync();

    public async Task<Tenant> CreateAsync(string name)
    {
        var tenant = new Tenant { Name = name };

        _db.Add(tenant);
        await _db.SaveChangesAsync();

        return tenant;
    }

    public async Task DisableAsync(Guid id)
    {
        var tenant = await _db.Set<Tenant>().FindAsync(id);
        tenant!.IsActive = false;

        await _db.SaveChangesAsync();
    }
}
