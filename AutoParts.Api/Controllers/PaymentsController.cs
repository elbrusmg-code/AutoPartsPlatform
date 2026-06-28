using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;

    public PaymentsController(IMonetizationService monetizationService)
    {
        _monetizationService = monetizationService;
    }

    [HttpPost("transactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePaymentTransaction(
        [FromBody] CreatePaymentTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        request ??= new CreatePaymentTransactionRequest();
        request.UserId = userId.Value;

        var result = await _monetizationService.CreatePaymentTransactionAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("transactions/{transactionNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentTransaction(
        string transactionNumber,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _monetizationService.GetPaymentTransactionAsync(
            transactionNumber,
            userId.Value,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
