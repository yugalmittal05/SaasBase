using Microsoft.AspNetCore.Builder;
using SaasBase.Notifications.Hubs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SaasBase.Notifications.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseSaasNotifications(this IApplicationBuilder app)
        {
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<NotificationHub>("/hubs/notifications");
            });

            return app;
        }
    }

}
