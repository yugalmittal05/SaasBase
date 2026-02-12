using Microsoft.AspNetCore.Mvc;
using SaasBase.Admin.Services;

namespace SaasBase.Admin.Controllers;

[ApiController]
[Route("api/admin/tenants")]
public class TenantsController : ControllerBase
{
    private readonly ITenantAdminService _service;

    public TenantsController(ITenantAdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create(string name)
        => Ok(await _service.CreateAsync(name));

    [HttpPost("{id}/disable")]
    public async Task<IActionResult> Disable(Guid id)
    {
        await _service.DisableAsync(id);
        return Ok();
    }
}
