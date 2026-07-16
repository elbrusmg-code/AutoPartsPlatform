using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController, Authorize, Route("api/promotions")]
public sealed class PromotionShopController : ControllerBase
{
    private readonly IPromotionShopService _service;
    public PromotionShopController(IPromotionShopService service) => _service = service;

    [HttpGet("shop")]
    public async Task<IActionResult> Shop(CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.GetShopAsync(userId.Value,ct)).ToActionResult(this);
    }

    [HttpGet("my-entitlements")]
    public async Task<IActionResult> Entitlements(CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.GetEntitlementsAsync(userId.Value,ct)).ToActionResult(this);
    }

    [HttpGet("my-listing-options")]
    public async Task<IActionResult> ListingOptions(CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.GetListingOptionsAsync(userId.Value,ct)).ToActionResult(this);
    }

    [HttpDelete("auto-bump/subscriptions/{subscriptionId:int}/listings/{listingId:int}")]
    public async Task<IActionResult> RemoveAutoBumpListing(int subscriptionId,int listingId,CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.RemoveAutoBumpListingAsync(userId.Value,subscriptionId,listingId,ct)).ToActionResult(this);
    }

    [HttpGet("shop/{packageCode}")]
    public async Task<IActionResult> Package(string packageCode,CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.GetPackageAsync(userId.Value,packageCode,ct)).ToActionResult(this);
    }

    [HttpPost("shop/activate")]
    public async Task<IActionResult> Activate([FromBody] ActivatePromotionShopRequest request,CancellationToken ct)
    {
        var userId=User.GetUserId(); if(!userId.HasValue)return Unauthorized();
        return (await _service.ActivateAsync(userId.Value,request,ct)).ToActionResult(this);
    }
}
