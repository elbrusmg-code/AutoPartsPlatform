using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;
[ApiController,Authorize,Route("api/promotions/seller-subscriptions")]
public class SellerSubscriptionsController:ControllerBase
{
 private readonly ISellerPackageService _service;public SellerSubscriptionsController(ISellerPackageService service)=>_service=service;
 [HttpGet("me")]public async Task<IActionResult> Mine(CancellationToken ct){var id=User.GetUserId();if(!id.HasValue)return Unauthorized();return(await _service.GetMineAsync(id.Value,ct)).ToActionResult(this);}
}
