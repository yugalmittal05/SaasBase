using SaasBase.Core.Entities;

namespace SaasBase.Notifications.Entities;

public class Notification : TenantEntity
{
    public Guid UserId { get; set; }
    public string Message { get; set; } = default!;
    public bool IsRead { get; set; }
}
