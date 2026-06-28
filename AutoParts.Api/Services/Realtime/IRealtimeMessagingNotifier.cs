namespace AutoParts.Api.Services.Realtime;

public interface IRealtimeMessagingNotifier
{
    Task NotifyMessageSentAsync(
        int conversationId,
        int senderUserId,
        int? receiverUserId,
        object messagePayload,
        CancellationToken cancellationToken = default);

    Task NotifyConversationReadAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task NotifyUnreadCountChangedAsync(
        int userId,
        int unreadCount,
        CancellationToken cancellationToken = default);
}
