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
[Route("api/admin/listings/moderation")]
public class AdminListingsModerationController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<AdminListingsModerationController> _logger;

    public AdminListingsModerationController(
        IAdminService adminService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<AdminListingsModerationController> logger)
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
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetListingModerationQueueAsync(
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("{listingId:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeStatus(
        int listingId,
        [FromBody] AdminChangeModerationStatusRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new AdminChangeModerationStatusRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _adminService.ChangeListingModerationStatusAsync(
            listingId,
            request,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyListingModerationAsync(result.Data, cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyListingModerationAsync(
        AdminModerationResultDto result,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!result.OwnerUserId.HasValue)
                return;

            var typeCode = result.Status switch
            {
                "approved" => "listing_approved",
                "rejected" => "listing_rejected",
                "blocked" => "listing_blocked",
                _ => null
            };

            if (typeCode is null)
                return;

            var title = result.Status switch
            {
                "approved" => "Elan təsdiqləndi",
                "rejected" => "Elan rədd edildi",
                "blocked" => "Elan bloklandı",
                _ => "Elan statusu yeniləndi"
            };

            title = result.Status switch
            {
                "approved" => "Elanınız təsdiqləndi",
                "rejected" => "Elanınız rədd edildi",
                "blocked" => "Elanınız bloklandı",
                _ => "Elan statusu yeniləndi"
            };
            var message = result.Status == "rejected" && !string.IsNullOrWhiteSpace(result.RejectionReason)
                ? $"Səbəb: {result.RejectionReason}"
                : null;
            var url = result.SellerProfileId.HasValue
                ? "/seller/listings"
                : "/account/listings";

            var userId = result.OwnerUserId.Value;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = typeCode,
                    Title = title,
                    Message = message,
                    TargetType = "listing",
                    TargetId = result.Id,
                    Url = url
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
                "Notification creation failed after listing moderation change for listing {ListingId}.",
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
