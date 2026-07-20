using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.PlatformSettings.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/platform/settings")]
public class PlatformSettingsController(IPlatformSettingsService settingsService) : ControllerBase
{
    [HttpGet("public")]
    public async Task<IActionResult> GetPublic(CancellationToken cancellationToken)
        => (await settingsService.GetPublicAsync(cancellationToken)).ToActionResult(this);
}
