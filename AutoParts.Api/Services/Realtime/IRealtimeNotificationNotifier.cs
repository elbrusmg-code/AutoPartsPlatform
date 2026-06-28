namespace AutoParts.Api.Services.Realtime;

public interface IRealtimeNotificationNotifier
{
    Task NotifyNotificationCreatedAsync(
        int userId,
        object payload,
        CancellationToken cancellationToken = default);

    Task NotifyUnreadNotificationCountChangedAsync(
        int userId,
        int unreadCount,
        CancellationToken cancellationToken = default);
}
