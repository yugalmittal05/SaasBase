using System;
using System.Threading.Tasks;

namespace SaasBase.Core.Interfaces;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}


