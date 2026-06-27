using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Messaging.Dtos;
using AutoParts.Business.Features.Messaging.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/messaging")]
public class MessagingController : ControllerBase
{
    private readonly IMessagingService _messagingService;

    public MessagingController(IMessagingService messagingService)
    {
        _messagingService = messagingService;
    }

    [HttpGet("conversations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyConversations(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetUserConversationsAsync(
            userId.Value,
            take,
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
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _messagingService.GetMessagesAsync(
            conversationId,
            userId.Value,
            take,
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
}
