using System.Threading.Tasks;

namespace SaasBase.Identity.Services;

public interface IAuthService
{
    Task<string?> LoginAsync(string email, string password);
    Task<bool> RegisterAsync(string email, string password, string name);
}
