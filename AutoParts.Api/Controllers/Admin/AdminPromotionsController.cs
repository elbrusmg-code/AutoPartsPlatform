using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/promotions")]
public class AdminPromotionsController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<AdminPromotionsController> _logger;

    public AdminPromotionsController(
        IMonetizationService monetizationService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<AdminPromotionsController> logger)
    {
        _monetizationService = monetizationService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPromotions(
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        var result = await _monetizationService.GetListingPromotionsAsync(
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPromotion(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetListingPromotionsAsync(
            100,
            cancellationToken);

        if (!result.Succeeded || result.Data is null)
            return result.ToActionResult(this);

        var promotion = result.Data.FirstOrDefault(item => item.Id == id);
        return promotion is null
            ? BadRequest(result.Message)
            : Ok(promotion);
    }

    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApprovePromotion(
        int id,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        var result = await _monetizationService.ApproveListingPromotionAsync(
            id,
            adminUserId.Value,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyPromotionStatusAsync(result.Data, approved: true, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("{id:int}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectPromotion(
        int id,
        [FromBody] RejectListingPromotionRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new RejectListingPromotionRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _monetizationService.RejectListingPromotionAsync(
            id,
            request,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyPromotionStatusAsync(result.Data, approved: false, cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyPromotionStatusAsync(
        ListingPromotionDto promotion,
        bool approved,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!promotion.OwnerUserId.HasValue)
                return;

            var userId = promotion.OwnerUserId.Value;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = approved ? "listing_promotion_approved" : "listing_promotion_rejected",
                    Title = approved ? "Elan önə çıxarıldı" : "Önə çıxarma rədd edildi",
                    Message = approved ? null : promotion.RejectionReason,
                    TargetType = "listing_promotion",
                    TargetId = promotion.Id,
                    Url = promotion.SellerProfileId.HasValue ? "/seller/listings" : "/account/listings"
                },
                cancellationToken);

            if (!notificationResult.Succeeded || notificationResult.Data is null)
                return;

            await _notificationNotifier.NotifyNotificationCreatedAsync(
                userId,
                notificationResult.Data,
                cancellationToken);

            var countResult = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
            if (countResult.Succeeded && countResult.Data is not null)
            {
                await _notificationNotifier.NotifyUnreadNotificationCountChangedAsync(
                    userId,
                    countResult.Data.UnreadCount,
                    cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Notification creation failed after promotion {PromotionId} status changed.",
                promotion.Id);
        }
    }
}
