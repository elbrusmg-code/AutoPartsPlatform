using AutoParts.Business.Features.PartCodes;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController, Route("api/part-codes")]
public class PartCodesController(IPartCodeService service) : ControllerBase
{
    [HttpGet("lookup")]
    public async Task<IActionResult> Lookup([FromQuery] string? code, CancellationToken ct) => Ok(await service.LookupAsync(code, ct));
}
