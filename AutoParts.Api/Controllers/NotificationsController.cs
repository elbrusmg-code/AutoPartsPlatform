using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Notifications.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _realtimeNotifier;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(
        INotificationService notificationService,
        IRealtimeNotificationNotifier realtimeNotifier,
        ILogger<NotificationsController> logger)
    {
        _notificationService = notificationService;
        _realtimeNotifier = realtimeNotifier;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _notificationService.GetUserNotificationsAsync(
            userId.Value,
            unreadOnly,
            take,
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

        var result = await _notificationService.GetUnreadCountAsync(
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("{id:int}/read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarkAsRead(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _notificationService.MarkAsReadAsync(
            id,
            userId.Value,
            cancellationToken);

        if (result.Succeeded)
            await NotifyUnreadCountChangedAsync(userId.Value, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _notificationService.MarkAllAsReadAsync(
            userId.Value,
            cancellationToken);

        if (result.Succeeded)
            await NotifyUnreadCountChangedAsync(userId.Value, cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyUnreadCountChangedAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var countResult = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
            if (countResult.Succeeded && countResult.Data is not null)
            {
                await _realtimeNotifier.NotifyUnreadNotificationCountChangedAsync(
                    userId,
                    countResult.Data.UnreadCount,
                    cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Realtime notification count update failed for user {UserId}.",
                userId);
        }
    }
}
