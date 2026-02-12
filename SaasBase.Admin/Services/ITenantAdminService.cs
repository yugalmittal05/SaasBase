using SaasBase.Tenancy.Entities;

namespace SaasBase.Admin.Services;

public interface ITenantAdminService
{
    Task<List<Tenant>> GetAllAsync();
    Task<Tenant> CreateAsync(string name);
    Task DisableAsync(Guid id);
}
