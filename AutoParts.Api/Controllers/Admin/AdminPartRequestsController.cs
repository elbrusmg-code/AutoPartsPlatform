using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/part-requests")]
public class AdminPartRequestsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminPartRequestsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetList(
        [FromQuery] AdminPartRequestQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetPartRequestsAsync(
            query ?? new AdminPartRequestQuery(),
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetail(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetPartRequestDetailAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }
}
