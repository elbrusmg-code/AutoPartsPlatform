using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.Monetization.Dtos;
using AutoParts.Business.Features.Monetization.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("api/admin/payments")]
public class AdminPaymentsController : ControllerBase
{
    private readonly IMonetizationService _monetizationService;

    public AdminPaymentsController(IMonetizationService monetizationService)
    {
        _monetizationService = monetizationService;
    }

    [HttpGet("providers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetProviders(CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPaymentProvidersAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("transactions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetLatestTransactions(
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _monetizationService.GetLatestPaymentTransactionsAsync(
            take,
            cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpGet("transactions/{transactionNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTransaction(
        string transactionNumber,
        CancellationToken cancellationToken)
    {
        var result = await _monetizationService.GetPaymentTransactionAsync(
            transactionNumber,
            cancellationToken: cancellationToken);

        return result.ToActionResult(this);
    }

    [HttpPatch("transactions/{transactionNumber}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeTransactionStatus(
        string transactionNumber,
        [FromBody] ChangePaymentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var adminUserId = User.GetUserId();
        if (!adminUserId.HasValue)
            return Unauthorized();

        request ??= new ChangePaymentStatusRequest();

        var result = await _monetizationService.ChangePaymentStatusAsync(
            transactionNumber,
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }
}
