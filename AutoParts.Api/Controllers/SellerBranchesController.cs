using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Sellers.Dtos;
using AutoParts.Business.Features.Sellers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/my/seller-profile/{sellerProfileId:int}/branches")]
public class SellerBranchesController : ControllerBase
{
    private readonly ISellerService _sellerService;

    public SellerBranchesController(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBranches(
        int sellerProfileId,
        CancellationToken cancellationToken)
    {
        var result = await _sellerService.GetBranchesAsync(sellerProfileId, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBranch(
        int sellerProfileId,
        [FromBody] CreateSellerBranchRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreateSellerBranchRequest();
        request.UserId = userId.Value;
        request.SellerProfileId = sellerProfileId;

        var result = await _sellerService.CreateBranchAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut("{branchId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBranch(
        int sellerProfileId,
        int branchId,
        [FromBody] UpdateSellerBranchRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new UpdateSellerBranchRequest();
        request.UserId = userId.Value;

        var result = await _sellerService.UpdateBranchAsync(branchId, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpDelete("{branchId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteBranch(
        int sellerProfileId,
        int branchId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _sellerService.DeleteBranchAsync(branchId, userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }
}
