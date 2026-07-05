using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/sellers/moderation")]
public class AdminSellersModerationController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<AdminSellersModerationController> _logger;

    public AdminSellersModerationController(
        IAdminService adminService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<AdminSellersModerationController> logger)
    {
        _adminService = adminService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetQueue(
        [FromQuery] string? status = null,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetSellerModerationQueueAsync(
            status,
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("{sellerProfileId:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeStatus(
        int sellerProfileId,
        [FromBody] AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new AdminChangeModerationStatusRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _adminService.ChangeSellerModerationStatusAsync(
            sellerProfileId,
            request,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifySellerModerationAsync(result.Data, cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifySellerModerationAsync(
        AdminModerationResultDto result,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!result.OwnerUserId.HasValue)
                return;

            var status = result.ModerationStatus ?? result.Status;
            var typeCode = status switch
            {
                "approved" => "seller_approved",
                "rejected" => "seller_rejected",
                "blocked" => "seller_blocked",
                _ => null
            };

            if (typeCode is null)
                return;

            var title = status switch
            {
                "approved" => "Satıcı profili təsdiqləndi",
                "rejected" => "Satıcı profili rədd edildi",
                "blocked" => "Satıcı profili bloklandı",
                _ => "Satıcı profili statusu yeniləndi"
            };

            var userId = result.OwnerUserId.Value;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = typeCode,
                    Title = title,
                    TargetType = "seller_profile",
                    TargetId = result.Id,
                    Url = "/account/seller/status"
                },
                cancellationToken);

            if (!notificationResult.Succeeded || notificationResult.Data is null)
                return;

            await _notificationNotifier.NotifyNotificationCreatedAsync(
                userId,
                notificationResult.Data,
                cancellationToken);

            await NotifyUnreadNotificationCountChangedAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Notification creation failed after seller moderation change for seller {SellerProfileId}.",
                result.Id);
        }
    }

    private async Task NotifyUnreadNotificationCountChangedAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var countResult = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
        if (countResult.Succeeded && countResult.Data is not null)
        {
            await _notificationNotifier.NotifyUnreadNotificationCountChangedAsync(
                userId,
                countResult.Data.UnreadCount,
                cancellationToken);
        }
    }
}
