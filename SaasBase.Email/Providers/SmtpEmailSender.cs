using MailKit.Net.Smtp;
using MimeKit;
using SaasBase.Core.Interfaces;
using SaasBase.Email.Options;

namespace SaasBase.Email.Providers
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailOptions _options;

        public SmtpEmailSender(EmailOptions options)
        {
            _options = options;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(MailboxAddress.Parse(_options.From));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = body
            };

            using var client = new SmtpClient();

            await client.ConnectAsync(_options.Host, _options.Port, false);
            await client.AuthenticateAsync(_options.User, _options.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}