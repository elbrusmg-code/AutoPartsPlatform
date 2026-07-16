using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController, Authorize, Route("api/promotions/auto-bump")]
public class AutoBumpController : ControllerBase
{
    private readonly IAutoBumpService _service;
    public AutoBumpController(IAutoBumpService service) => _service = service;
    [HttpGet("my-listings")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var id = User.GetUserId(); if (!id.HasValue) return Unauthorized();
        return (await _service.GetMineAsync(id.Value, ct)).ToActionResult(this);
    }
}
