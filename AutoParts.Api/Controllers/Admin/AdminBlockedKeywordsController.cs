using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/blocked-keywords")]
public class AdminBlockedKeywordsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminBlockedKeywordsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBlockedKeywords(
        [FromQuery] string? scopeCode = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetBlockedKeywordsAsync(
            scopeCode,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBlockedKeyword(
        [FromBody] CreateBlockedKeywordRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new CreateBlockedKeywordRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _adminService.CreateBlockedKeywordAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBlockedKeyword(
        int id,
        [FromBody] UpdateBlockedKeywordRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new UpdateBlockedKeywordRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _adminService.UpdateBlockedKeywordAsync(
            id,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteBlockedKeyword(
        int id,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        var result = await _adminService.DeleteBlockedKeywordAsync(
            id,
            adminUserId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
