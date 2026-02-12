using Microsoft.Extensions.DependencyInjection;
using SaasBase.Core.Interfaces;
using SaasBase.Notifications.Hubs;
using SaasBase.Notifications.Services;

namespace SaasBase.Notifications.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSaasNotifications(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
