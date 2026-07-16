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
    private readonly IAutoBumpService _autoBumpService;
    private readonly ISellerPackageService _sellerPackageService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<AdminPromotionsController> _logger;

    public AdminPromotionsController(
        IMonetizationService monetizationService,
        IAutoBumpService autoBumpService,
        ISellerPackageService sellerPackageService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<AdminPromotionsController> logger)
    {
        _monetizationService = monetizationService;
        _autoBumpService = autoBumpService;
        _sellerPackageService = sellerPackageService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
    }

    [HttpPost("seller-subscriptions/activate")]
    public async Task<IActionResult> ActivateSellerSubscription([FromBody] ActivateSellerPackageRequest request,CancellationToken ct){var id=User.GetUserId();if(!id.HasValue)return Unauthorized();request??=new();request.AdminUserId=id.Value;return(await _sellerPackageService.ActivateAsync(request,ct)).ToActionResult(this);}
    [HttpGet("seller-subscriptions")]
    public async Task<IActionResult> SellerSubscriptions(CancellationToken ct)=>(await _sellerPackageService.GetAdminAsync(ct)).ToActionResult(this);
    [HttpGet("seller-subscriptions/{id:int}")]
    public async Task<IActionResult> SellerSubscription(int id,CancellationToken ct)=>(await _sellerPackageService.GetAsync(id,ct)).ToActionResult(this);
    [HttpPatch("seller-subscriptions/{id:int}/{operation}")]
    public async Task<IActionResult> ChangeSellerSubscription(int id,string operation,[FromBody] SellerPackageActionRequest request,CancellationToken ct){var userId=User.GetUserId();if(!userId.HasValue)return Unauthorized();if(operation is not("cancel" or "suspend" or "resume"))return NotFound();request??=new();request.AdminUserId=userId.Value;return(await _sellerPackageService.ChangeStatusAsync(id,operation,request,ct)).ToActionResult(this);}

    [HttpPost("auto-bump/activate")]
    public async Task<IActionResult> ActivateAutoBump([FromBody] ActivateAutoBumpRequest request, CancellationToken ct)
    {
        var id = User.GetUserId(); if (!id.HasValue) return Unauthorized();
        request ??= new ActivateAutoBumpRequest(); request.AdminUserId = id.Value;
        return (await _autoBumpService.ActivateAsync(request, ct)).ToActionResult(this);
    }

    [HttpPatch("auto-bump/{id:int}/{operation}")]
    public async Task<IActionResult> ChangeAutoBump(int id, string operation, [FromBody] AutoBumpActionRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId(); if (!userId.HasValue) return Unauthorized();
        if (operation is not ("cancel" or "suspend" or "resume")) return NotFound();
        request ??= new AutoBumpActionRequest(); request.AdminUserId = userId.Value;
        return (await _autoBumpService.ChangeStatusAsync(id, operation, request, ct)).ToActionResult(this);
    }

    [HttpGet("auto-bump/subscriptions")]
    public async Task<IActionResult> GetAutoBumps(CancellationToken ct) => (await _autoBumpService.GetAdminSubscriptionsAsync(ct)).ToActionResult(this);

    [HttpGet("auto-bump/worker-runs")]
    public async Task<IActionResult> GetAutoBumpRuns(CancellationToken ct) => (await _autoBumpService.GetWorkerRunsAsync(ct)).ToActionResult(this);

    [HttpPost("auto-bump/run-once")]
    public async Task<IActionResult> RunAutoBumpOnce(CancellationToken ct) => Ok(await _autoBumpService.RunDueAsync(ct));

    [HttpGet("packages")]
    public async Task<IActionResult> GetPackages(CancellationToken cancellationToken) =>
        (await _monetizationService.GetAdminPromotionPackagesAsync(cancellationToken)).ToActionResult(this);

    [HttpGet("packages/{id:int}")]
    public async Task<IActionResult> GetPackage(int id, CancellationToken cancellationToken) =>
        (await _monetizationService.GetAdminPromotionPackageAsync(id, cancellationToken)).ToActionResult(this);

    [HttpPost("packages")]
    public async Task<IActionResult> CreatePackage([FromBody] UpsertPromotionPackageRequest request, CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue) return Unauthorized();
        request ??= new UpsertPromotionPackageRequest();
        request.AdminUserId = adminUserId.Value;
        return (await _monetizationService.CreatePromotionPackageAsync(request, cancellationToken)).ToActionResult(this);
    }

    [HttpPut("packages/{id:int}")]
    public async Task<IActionResult> UpdatePackage(int id, [FromBody] UpsertPromotionPackageRequest request, CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue) return Unauthorized();
        request ??= new UpsertPromotionPackageRequest();
        request.AdminUserId = adminUserId.Value;
        return (await _monetizationService.UpdatePromotionPackageAsync(id, request, cancellationToken)).ToActionResult(this);
    }

    [HttpPatch("packages/{id:int}/status")]
    public async Task<IActionResult> ChangePackageStatus(int id, [FromBody] ChangePromotionPackageStatusRequest request, CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue) return Unauthorized();
        request ??= new ChangePromotionPackageStatusRequest();
        request.AdminUserId = adminUserId.Value;
        return (await _monetizationService.ChangePromotionPackageStatusAsync(id, request, cancellationToken)).ToActionResult(this);
    }

    [HttpPost("packages/{packageId:int}/plans")]
    public async Task<IActionResult> CreatePlan(int packageId,[FromBody] UpsertPromotionPackagePlanRequest request,CancellationToken ct){var id=User.GetUserId();if(!id.HasValue)return Unauthorized();request??=new();request.AdminUserId=id.Value;return(await _monetizationService.SavePromotionPackagePlanAsync(packageId,null,request,ct)).ToActionResult(this);}
    [HttpPut("packages/{packageId:int}/plans/{planId:int}")]
    public async Task<IActionResult> UpdatePlan(int packageId,int planId,[FromBody] UpsertPromotionPackagePlanRequest request,CancellationToken ct){var id=User.GetUserId();if(!id.HasValue)return Unauthorized();request??=new();request.AdminUserId=id.Value;return(await _monetizationService.SavePromotionPackagePlanAsync(packageId,planId,request,ct)).ToActionResult(this);}
    [HttpDelete("packages/{packageId:int}/plans/{planId:int}")]
    public async Task<IActionResult> ArchivePlan(int packageId,int planId,CancellationToken ct){var id=User.GetUserId();if(!id.HasValue)return Unauthorized();return(await _monetizationService.ArchivePromotionPackagePlanAsync(packageId,planId,id.Value,ct)).ToActionResult(this);}

    [HttpPost("credits/grant")]
    public async Task<IActionResult> GrantCredits([FromBody] AdminGrantPromotionCreditsRequest request, CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue) return Unauthorized();
        request ??= new AdminGrantPromotionCreditsRequest();
        request.AdminUserId = adminUserId.Value;
        return (await _monetizationService.GrantPromotionCreditsAsync(request, cancellationToken)).ToActionResult(this);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPromotions(
        [FromQuery] string? status = null,
        [FromQuery] string? type = null,
        [FromQuery] int? listingId = null,
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        var result = await _monetizationService.GetListingPromotionsAsync(
            status,
            type,
            listingId,
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPromotion(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetListingPromotionsAsync(
            take: 200,
            cancellationToken: cancellationToken);

        if (!result.Succeeded || result.Data is null)
            return result.ToActionResult(this);

        var promotion = result.Data.FirstOrDefault(item => item.Id == id);
        return promotion is null
            ? NotFound()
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
            await NotifyPromotionStatusAsync(result.Data, status: "approved", cancellationToken);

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
            await NotifyPromotionStatusAsync(result.Data, status: "rejected", cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelPromotion(
        int id,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        var result = await _monetizationService.CancelAdminListingPromotionAsync(
            id,
            adminUserId.Value,
            cancellationToken);

        if (result.Succeeded && result.Data is not null)
            await NotifyPromotionStatusAsync(result.Data, status: "cancelled", cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyPromotionStatusAsync(
        ListingPromotionDto promotion,
        string status,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!promotion.OwnerUserId.HasValue)
                return;

            var userId = promotion.OwnerUserId.Value;
            var (typeCode, title) = status switch
            {
                "approved" => ("listing_promotion_approved", "Elan önə çıxarıldı"),
                "rejected" => ("listing_promotion_rejected", "Önə çıxarma rədd edildi"),
                "cancelled" => ("listing_promotion_cancelled", "Promosiya ləğv edildi"),
                _ => ("listing_promotion_updated", "Promosiya statusu yeniləndi")
            };

            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = typeCode,
                    Title = title,
                    Message = status == "rejected" ? promotion.RejectionReason : null,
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
                "Notification creation failed after promotion {PromotionId} status changed to {Status}.",
                promotion.Id,
                status);
        }
    }
}
