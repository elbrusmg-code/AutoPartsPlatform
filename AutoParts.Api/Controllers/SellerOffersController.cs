using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Business.Features.PartRequests.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/part-requests")]
public class SellerOffersController : ControllerBase
{
    private readonly IPartRequestService _partRequestService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<SellerOffersController> _logger;

    public SellerOffersController(
        IPartRequestService partRequestService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<SellerOffersController> logger)
    {
        _partRequestService = partRequestService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpGet("{partRequestId:int}/offers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOffersByRequest(
        int partRequestId,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetOffersByRequestAsync(
            partRequestId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("offers/{offerId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOfferDetail(
        int offerId,
        CancellationToken cancellationToken)
    {
        var result = await _partRequestService.GetOfferDetailAsync(offerId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{partRequestId:int}/offers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOffer(
        int partRequestId,
        [FromBody] CreateSellerOfferRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateSellerOfferRequest();
        request.UserId = userId.Value;
        request.PartRequestId = partRequestId;

        var result = await _partRequestService.CreateOfferAsync(request, cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyOfferReceivedAsync(result.Data, cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPut("offers/{offerId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOffer(
        int offerId,
        [FromBody] UpdateSellerOfferRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdateSellerOfferRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.UpdateOfferAsync(
            offerId,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("offers/{offerId:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeOfferStatus(
        int offerId,
        [FromBody] ChangeSellerOfferStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new ChangeSellerOfferStatusRequest();
        request.UserId = userId.Value;

        var result = await _partRequestService.ChangeOfferStatusAsync(
            offerId,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyOfferReceivedAsync(
        SellerOfferMutationResultDto offer,
        CancellationToken cancellationToken)
    {
        try
        {
            var partRequestResult = await _partRequestService.GetDetailAsync(
                offer.PartRequestId,
                cancellationToken);

            if (!partRequestResult.Succeeded ||
                partRequestResult.Data is null ||
                partRequestResult.Data.UserId <= 0)
            {
                return;
            }

            var userId = partRequestResult.Data.UserId;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = "offer_received",
                    Title = "Yeni təklif",
                    Message = "Ehtiyat hissəsi sorğunuz üçün yeni təklif aldınız.",
                    TargetType = "part_request",
                    TargetId = offer.PartRequestId,
                    Url = $"/account/requests/{offer.PartRequestId}"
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
                "Notification creation failed after seller offer {OfferId} was created.",
                offer.Id);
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
