using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using SaasBase.Identity.Entities;
using SaasBase.Identity.Configurations;
using SaasBase.Identity.Services;

namespace SaasBase.Identity.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSaasIdentity(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
