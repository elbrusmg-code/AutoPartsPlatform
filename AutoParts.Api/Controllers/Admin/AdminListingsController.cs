using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Admin.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/listings")]
public class AdminListingsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminListingsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetail(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetListingDetailAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }
}
