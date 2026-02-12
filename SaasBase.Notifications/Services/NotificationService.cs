using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SaasBase.Core.Interfaces;
using SaasBase.Notifications.Entities;
using SaasBase.Notifications.Hubs;

namespace SaasBase.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly DbContext _db;
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationService(DbContext db, IHubContext<NotificationHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    public async Task NotifyAsync(Guid userId, string message)
    {
        var notification = new Notification
        {
            UserId = userId,
            Message = message
        };

        _db.Add(notification);
        await _db.SaveChangesAsync();

        await _hub.Clients.User(userId.ToString())
            .SendAsync("receive", message);
    }
}
