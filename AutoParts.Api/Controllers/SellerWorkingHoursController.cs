using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Sellers.Dtos;
using AutoParts.Business.Features.Sellers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/my/seller-profile/{sellerProfileId:int}/working-hours")]
public class SellerWorkingHoursController : ControllerBase
{
    private readonly ISellerService _sellerService;

    public SellerWorkingHoursController(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetWorkingHours(
        int sellerProfileId,
        CancellationToken cancellationToken)
    {
        var result = await _sellerService.GetWorkingHoursAsync(sellerProfileId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateWorkingHours(
        int sellerProfileId,
        [FromBody] UpdateSellerWorkingHoursRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdateSellerWorkingHoursRequest();
        request.UserId = userId.Value;
        request.SellerProfileId = sellerProfileId;

        var result = await _sellerService.UpdateWorkingHoursAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }
}
