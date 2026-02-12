using SaasBase.Core.Interfaces;

namespace SaasBase.Email.Jobs
{
    public class EmailJob
    {
        private readonly IEmailSender _sender;

        public EmailJob(IEmailSender sender)
        {
            _sender = sender;
        }

        public async Task Send(string to, string subject, string body)
        {
            await _sender.SendAsync(to, subject, body);
        }
    }
}