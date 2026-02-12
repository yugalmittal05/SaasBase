using Microsoft.Extensions.DependencyInjection;
using SaasBase.Core.Interfaces;
using SaasBase.Email.Options;
using SaasBase.Email.Providers;

namespace SaasBase.Email.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSaasEmail(
            this IServiceCollection services,
            Action<EmailOptions> configure)
        {
            var options = new EmailOptions();
            configure(options);

            services.AddSingleton(options);
            services.AddScoped<IEmailSender, SmtpEmailSender>();

            return services;
        }
    }
}