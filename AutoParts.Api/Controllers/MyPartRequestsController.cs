using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using AutoParts.Business.Features.PartRequests.Interfaces;
using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Business.Features.Sellers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/my/part-requests")]
public class MyPartRequestsController : ControllerBase
{
    private readonly IPartRequestService _partRequestService;
    private readonly ISellerService _sellerService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<MyPartRequestsController> _logger;

    public MyPartRequestsController(
        IPartRequestService partRequestService,
        ISellerService sellerService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<MyPartRequestsController> logger)
    {
        _partRequestService = partRequestService;
        _sellerService = sellerService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOwnedDetail(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _partRequestService.GetOwnedDetailAsync(
            id,
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("{requestId:int}/offers/{offerId:int}/accept")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AcceptOffer(
        int requestId,
        int offerId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var pendingOffersBeforeChange = await GetPendingOffersBeforeChangeAsync(
            requestId,
            userId.Value,
            cancellationToken);

        var result = await _partRequestService.AcceptOfferAsync(
            requestId,
            offerId,
            userId.Value,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
        {
            await NotifyOfferAcceptedAsync(
                result.Data,
                offerId,
                pendingOffersBeforeChange,
                cancellationToken);
        }

        return result.ToActionResult(this);
    }

    [HttpPost("{requestId:int}/offers/{offerId:int}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectOffer(
        int requestId,
        int offerId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _partRequestService.RejectOfferAsync(
            requestId,
            offerId,
            userId.Value,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
        {
            var rejectedOffer = result.Data.Offers.FirstOrDefault(offer => offer.Id == offerId);
            if (rejectedOffer is not null)
            {
                await NotifySellerOfferStatusAsync(
                    result.Data.Id,
                    rejectedOffer,
                    "offer_rejected",
                    "Təklifiniz rədd edildi",
                    "Müştəri təklifinizi rədd etdi.",
                    cancellationToken);
            }
        }

        return result.ToActionResult(this);
    }

    private async Task<List<SellerOfferDetailDto>> GetPendingOffersBeforeChangeAsync(
        int requestId,
        int userId,
        CancellationToken cancellationToken)
    {
        var detailResult = await _partRequestService.GetOwnedDetailAsync(
            requestId,
            userId,
            cancellationToken);

        if (!detailResult.Succeeded || detailResult.Data is null)
            return new List<SellerOfferDetailDto>();

        return detailResult.Data.Offers
            .Where(offer => IsStatus(offer.Status, "Pending"))
            .ToList();
    }

    private async Task NotifyOfferAcceptedAsync(
        PartRequestDetailDto request,
        int acceptedOfferId,
        IReadOnlyCollection<SellerOfferDetailDto> pendingOffersBeforeChange,
        CancellationToken cancellationToken)
    {
        var acceptedOffer = request.Offers.FirstOrDefault(offer => offer.Id == acceptedOfferId);
        if (acceptedOffer is not null)
        {
            await NotifySellerOfferStatusAsync(
                request.Id,
                acceptedOffer,
                "offer_accepted",
                "Təklifiniz qəbul edildi",
                "Müştəri təklifinizi qəbul etdi.",
                cancellationToken);
        }

        var affectedPendingOfferIds = pendingOffersBeforeChange
            .Where(offer => offer.Id != acceptedOfferId)
            .Select(offer => offer.Id)
            .ToHashSet();

        foreach (var rejectedOffer in request.Offers.Where(offer =>
            affectedPendingOfferIds.Contains(offer.Id) &&
            IsStatus(offer.Status, "Rejected")))
        {
            await NotifySellerOfferStatusAsync(
                request.Id,
                rejectedOffer,
                "offer_rejected",
                    "Təklifiniz rədd edildi",
                    "Müştəri başqa təklifi qəbul etdiyi üçün bu təklif rədd edildi.",
                cancellationToken);
        }
    }

    private async Task NotifySellerOfferStatusAsync(
        int requestId,
        SellerOfferDetailDto offer,
        string typeCode,
        string title,
        string message,
        CancellationToken cancellationToken)
    {
        try
        {
            var sellerResult = await _sellerService.GetDetailAsync(
                offer.SellerProfileId,
                cancellationToken);

            if (!sellerResult.Succeeded ||
                sellerResult.Data is null ||
                sellerResult.Data.UserId <= 0)
            {
                return;
            }

            var sellerUserId = sellerResult.Data.UserId;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = sellerUserId,
                    TypeCode = typeCode,
                    Title = title,
                    Message = message,
                    TargetType = "seller_offer",
                    TargetId = offer.Id,
                    Url = $"/seller/requests/{requestId}"
                },
                cancellationToken);

            if (!notificationResult.Succeeded || notificationResult.Data is null)
                return;

            await _notificationNotifier.NotifyNotificationCreatedAsync(
                sellerUserId,
                notificationResult.Data,
                cancellationToken);

            var countResult = await _notificationService.GetUnreadCountAsync(
                sellerUserId,
                cancellationToken);

            if (countResult.Succeeded && countResult.Data is not null)
            {
                await _notificationNotifier.NotifyUnreadNotificationCountChangedAsync(
                    sellerUserId,
                    countResult.Data.UnreadCount,
                    cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Notification creation failed after seller offer {OfferId} status changed.",
                offer.Id);
        }
    }

    private static bool IsStatus(string? actual, string expected)
    {
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }
}
