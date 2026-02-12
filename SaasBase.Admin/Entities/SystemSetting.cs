using SaasBase.Core.Entities;

namespace SaasBase.Admin.Entities;

public class SystemSetting : BaseEntity
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}
