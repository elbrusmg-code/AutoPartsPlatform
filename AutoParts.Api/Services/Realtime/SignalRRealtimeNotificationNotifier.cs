using AutoParts.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AutoParts.Api.Services.Realtime;

public class SignalRRealtimeNotificationNotifier : IRealtimeNotificationNotifier
{
    private const string NotificationCreatedEvent = "notification.created";
    private const string UnreadNotificationCountChangedEvent = "notification.unread-count.changed";

    private readonly IHubContext<MessagingHub> _hubContext;

    public SignalRRealtimeNotificationNotifier(IHubContext<MessagingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyNotificationCreatedAsync(
        int userId,
        object payload,
        CancellationToken cancellationToken = default)
    {
        return _hubContext.Clients
            .Group(MessagingHub.UserGroupName(userId))
            .SendAsync(NotificationCreatedEvent, payload, cancellationToken);
    }

    public Task NotifyUnreadNotificationCountChangedAsync(
        int userId,
        int unreadCount,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            userId,
            unreadCount
        };

        return _hubContext.Clients
            .Group(MessagingHub.UserGroupName(userId))
            .SendAsync(UnreadNotificationCountChangedEvent, payload, cancellationToken);
    }
}
