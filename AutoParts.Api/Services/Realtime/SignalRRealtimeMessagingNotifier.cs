using AutoParts.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AutoParts.Api.Services.Realtime;

public class SignalRRealtimeMessagingNotifier : IRealtimeMessagingNotifier
{
    private const string MessageSentEvent = "message.sent";
    private const string ConversationReadEvent = "conversation.read";
    private const string UnreadCountChangedEvent = "unread-count.changed";

    private readonly IHubContext<MessagingHub> _hubContext;

    public SignalRRealtimeMessagingNotifier(IHubContext<MessagingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyMessageSentAsync(
        int conversationId,
        int senderUserId,
        int? receiverUserId,
        object messagePayload,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            conversationId,
            senderUserId,
            receiverUserId,
            message = messagePayload
        };

        await _hubContext.Clients
            .Group(MessagingHub.ConversationGroupName(conversationId))
            .SendAsync(MessageSentEvent, payload, cancellationToken);

        await _hubContext.Clients
            .Group(MessagingHub.UserGroupName(senderUserId))
            .SendAsync(MessageSentEvent, payload, cancellationToken);

        if (receiverUserId.HasValue)
        {
            await _hubContext.Clients
                .Group(MessagingHub.UserGroupName(receiverUserId.Value))
                .SendAsync(MessageSentEvent, payload, cancellationToken);
        }
    }

    public Task NotifyConversationReadAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            conversationId,
            userId,
            readAtUtc = DateTime.UtcNow
        };

        return _hubContext.Clients
            .Group(MessagingHub.ConversationGroupName(conversationId))
            .SendAsync(ConversationReadEvent, payload, cancellationToken);
    }

    public Task NotifyUnreadCountChangedAsync(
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
            .SendAsync(UnreadCountChangedEvent, payload, cancellationToken);
    }
}
