using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Messaging.Dtos;
using AutoParts.Business.Features.Messaging.Interfaces;
using AutoParts.Business.Features.Messaging.Services;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/messaging")]
public class MessagingController : ControllerBase
{
    private readonly IMessagingService _messagingService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeMessagingNotifier _realtimeNotifier;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<MessagingController> _logger;

    public MessagingController(
        IMessagingService messagingService,
        INotificationService notificationService,
        IRealtimeMessagingNotifier realtimeNotifier,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<MessagingController> logger)
    {
        _messagingService = messagingService;
        _notificationService = notificationService;
        _realtimeNotifier = realtimeNotifier;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpGet("conversations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyConversations(
        [FromQuery] int take = 20,
        [FromQuery] bool archived = false,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetUserConversationsAsync(
            userId.Value,
            take,
            archived,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("conversations/{conversationId:int}/archive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ArchiveConversation(
        int conversationId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.SetArchivedAsync(
            conversationId,
            userId.Value,
            isArchived: true,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("conversations/{conversationId:int}/unarchive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UnarchiveConversation(
        int conversationId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.SetArchivedAsync(
            conversationId,
            userId.Value,
            isArchived: false,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("conversations/{conversationId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetConversationDetail(
        int conversationId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetConversationDetailAsync(
            conversationId,
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("conversations/{conversationId:int}/messages")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMessages(
        int conversationId,
        [FromQuery] int take = 50,
        [FromQuery] int? beforeMessageId = null,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetMessagesAsync(
            conversationId,
            userId.Value,
            take,
            beforeMessageId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("conversations/listing")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StartListingConversation(
        [FromBody] StartListingConversationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new StartListingConversationRequest();
        request.BuyerUserId = userId.Value;

        var result = await _messagingService.StartListingConversationAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("messages")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendMessage(
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new SendMessageRequest();
        request.SenderUserId = userId.Value;

        var result = await _messagingService.SendMessageAsync(
            request,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyMessageSentAsync(result.Data, userId.Value, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("conversations/{conversationId:int}/share-seller-location")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ShareSellerLocation(
        int conversationId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.ShareSellerLocationAsync(
            conversationId,
            userId.Value,
            cancellationToken);

        if (!result.Succeeded &&
            result.Errors.Contains(MessagingService.SellerLocationForbiddenError))
        {
            return Forbid();
        }

        if (result.Succeeded && result.Data is not null)
            await NotifyMessageSentAsync(result.Data, userId.Value, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("conversations/{conversationId:int}/read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarkAsRead(
        int conversationId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var request = new MarkConversationReadRequest
        {
            ConversationId = conversationId,
            UserId = userId.Value
        };

        var result = await _messagingService.MarkAsReadAsync(
            request,
            cancellationToken);

        if (result.Succeeded)
            await NotifyConversationReadAsync(conversationId, userId.Value, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("unread-count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetUnreadCountAsync(
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyMessageSentAsync(
        MessageDto message,
        int senderUserId,
        CancellationToken cancellationToken)
    {
        try
        {
            var receiverUserId = await ResolveReceiverUserIdAsync(
                message.ConversationId,
                senderUserId,
                cancellationToken);

            await _realtimeNotifier.NotifyMessageSentAsync(
                message.ConversationId,
                senderUserId,
                receiverUserId,
                message,
                cancellationToken);

            if (receiverUserId.HasValue)
            {
                await CreateMessageNotificationAsync(
                    receiverUserId.Value,
                    message,
                    cancellationToken);

                var unreadCountResult = await _messagingService.GetUnreadCountAsync(
                    receiverUserId.Value,
                    cancellationToken);

                if (unreadCountResult.Succeeded && unreadCountResult.Data is not null)
                {
                    await _realtimeNotifier.NotifyUnreadCountChangedAsync(
                        receiverUserId.Value,
                        unreadCountResult.Data.Count,
                        cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Realtime notification failed after sending message {MessageId}.",
                message.Id);
        }
    }

    private async Task NotifyConversationReadAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _realtimeNotifier.NotifyConversationReadAsync(
                conversationId,
                userId,
                cancellationToken);

            var unreadCountResult = await _messagingService.GetUnreadCountAsync(
                userId,
                cancellationToken);

            if (unreadCountResult.Succeeded && unreadCountResult.Data is not null)
            {
                await _realtimeNotifier.NotifyUnreadCountChangedAsync(
                    userId,
                    unreadCountResult.Data.Count,
                    cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Realtime notification failed after marking conversation {ConversationId} as read.",
                conversationId);
        }
    }

    private async Task CreateMessageNotificationAsync(
        int receiverUserId,
        MessageDto message,
        CancellationToken cancellationToken)
    {
        var notificationResult = await _notificationService.CreateAsync(
            new CreateNotificationRequest
            {
                UserId = receiverUserId,
                TypeCode = "message_received",
                Title = "Yeni mesaj",
                Message = string.IsNullOrWhiteSpace(message.Body)
                    ? "Yeni mesaj aldınız."
                    : message.Body.Length > 120
                        ? $"{message.Body[..120]}..."
                        : message.Body,
                TargetType = "conversation",
                TargetId = message.ConversationId,
                Url = $"/messages/{message.ConversationId}"
            },
            cancellationToken);

        if (!notificationResult.Succeeded || notificationResult.Data is null)
            return;

        await _notificationNotifier.NotifyNotificationCreatedAsync(
            receiverUserId,
            notificationResult.Data,
            cancellationToken);

        var countResult = await _notificationService.GetUnreadCountAsync(
            receiverUserId,
            cancellationToken);

        if (countResult.Succeeded && countResult.Data is not null)
        {
            await _notificationNotifier.NotifyUnreadNotificationCountChangedAsync(
                receiverUserId,
                countResult.Data.UnreadCount,
                cancellationToken);
        }
    }

    private async Task<int?> ResolveReceiverUserIdAsync(
        int conversationId,
        int senderUserId,
        CancellationToken cancellationToken)
    {
        var conversationResult = await _messagingService.GetConversationDetailAsync(
            conversationId,
            senderUserId,
            cancellationToken);

        if (!conversationResult.Succeeded || conversationResult.Data is null)
            return null;

        var receiverUserId = conversationResult.Data.Participants
            .Select(participant => participant.UserId)
            .FirstOrDefault(participantUserId => participantUserId != senderUserId);

        return receiverUserId > 0 ? receiverUserId : null;
    }
}
