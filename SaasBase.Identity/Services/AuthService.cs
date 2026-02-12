using Microsoft.AspNetCore.Identity;
using SaasBase.Identity.Entities;
using System.Threading.Tasks;

namespace SaasBase.Identity.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;

    public AuthService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> RegisterAsync(string email, string password, string name)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = name
        };

        var result = await _userManager.CreateAsync(user, password);
        return result.Succeeded;
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null) return null;

        var valid = await _userManager.CheckPasswordAsync(user, password);

        return valid ? "VALID" : null; // JWT added later
    }
}
