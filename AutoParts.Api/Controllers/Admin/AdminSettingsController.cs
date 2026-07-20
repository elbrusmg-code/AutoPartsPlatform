using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Admin.Dtos;
using AutoParts.Business.Features.Admin.Interfaces;
using AutoParts.Business.Features.PlatformSettings.Dtos;
using AutoParts.Business.Features.PlatformSettings.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/settings")]
public class AdminSettingsController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IPlatformSettingsService _platformSettingsService;

    public AdminSettingsController(IAdminService adminService, IPlatformSettingsService platformSettingsService)
    {
        _adminService = adminService;
        _platformSettingsService = platformSettingsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings(CancellationToken cancellationToken)
        => (await _platformSettingsService.GetAdminAsync(cancellationToken)).ToActionResult(this);

    [HttpPut]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdatePlatformSettingsRequest request, CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue) return Unauthorized();
        return (await _platformSettingsService.UpdateAsync(request, adminUserId.Value, cancellationToken)).ToActionResult(this);
    }

    [HttpGet("public")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPublicSettings(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetPublicSettingsAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSettingByKey(
        string key,
        CancellationToken cancellationToken)
    {
        var result = await _adminService.GetSettingByKeyAsync(key, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPut("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSetting(
        string key,
        [FromBody] UpdateSystemSettingRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new UpdateSystemSettingRequest();
        request.AdminUserId = adminUserId.Value;

        var result = await _adminService.UpdateSettingAsync(
            key,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
