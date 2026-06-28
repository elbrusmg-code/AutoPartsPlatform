using AutoParts.Api.Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AutoParts.Api.Hubs;

[Authorize]
public class MessagingHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.GetUserId();
        if (!userId.HasValue)
        {
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            UserGroupName(userId.Value),
            Context.ConnectionAborted);

        await base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        return base.OnDisconnectedAsync(exception);
    }

    public Task JoinConversation(int conversationId)
    {
        if (conversationId <= 0)
            throw new HubException("Conversation id is required.");

        return Groups.AddToGroupAsync(
            Context.ConnectionId,
            ConversationGroupName(conversationId),
            Context.ConnectionAborted);
    }

    public Task LeaveConversation(int conversationId)
    {
        if (conversationId <= 0)
            throw new HubException("Conversation id is required.");

        return Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            ConversationGroupName(conversationId),
            Context.ConnectionAborted);
    }

    public object Ping()
    {
        return new
        {
            serverTimeUtc = DateTime.UtcNow
        };
    }

    internal static string UserGroupName(int userId)
    {
        return $"user:{userId}";
    }

    internal static string ConversationGroupName(int conversationId)
    {
        return $"conversation:{conversationId}";
    }
}
