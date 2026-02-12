using System;
using System.Threading.Tasks;

namespace SaasBase.Core.Interfaces;

public interface INotificationService
{
    Task NotifyAsync(Guid userId, string message);
}
