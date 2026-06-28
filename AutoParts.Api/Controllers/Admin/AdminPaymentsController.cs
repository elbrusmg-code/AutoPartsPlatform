using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Services.Realtime;
using AutoParts.Business.Features.Notifications.Dtos;
using AutoParts.Business.Features.Notifications.Interfaces;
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
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotificationNotifier _notificationNotifier;
    private readonly ILogger<AdminPaymentsController> _logger;

    public AdminPaymentsController(
        IMonetizationService monetizationService,
        INotificationService notificationService,
        IRealtimeNotificationNotifier notificationNotifier,
        ILogger<AdminPaymentsController> logger)
    {
        _monetizationService = monetizationService;
        _notificationService = notificationService;
        _notificationNotifier = notificationNotifier;
        _logger = logger;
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

        if (result.Succeeded && result.Data is not null)
            await NotifyPaymentStatusAsync(result.Data, cancellationToken);

        return result.ToActionResult(this);
    }

    private async Task NotifyPaymentStatusAsync(
        PaymentTransactionDto transaction,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!transaction.UserId.HasValue)
                return;

            var typeCode = transaction.StatusCode switch
            {
                "paid" => "payment_paid",
                "failed" => "payment_failed",
                _ => null
            };

            if (typeCode is null)
                return;

            var title = transaction.StatusCode == "paid"
                ? "Ödəniş təsdiqləndi"
                : "Ödəniş uğursuz oldu";

            var userId = transaction.UserId.Value;
            var notificationResult = await _notificationService.CreateAsync(
                new CreateNotificationRequest
                {
                    UserId = userId,
                    TypeCode = typeCode,
                    Title = title,
                    TargetType = "payment_transaction",
                    TargetId = transaction.Id,
                    Url = $"/payments/transactions/{transaction.TransactionNumber}"
                },
                cancellationToken);

            if (!notificationResult.Succeeded || notificationResult.Data is null)
                return;

            await _notificationNotifier.NotifyNotificationCreatedAsync(
                userId,
                notificationResult.Data,
                cancellationToken);

            await NotifyUnreadNotificationCountChangedAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Notification creation failed after payment transaction {TransactionNumber} status changed.",
                transaction.TransactionNumber);
        }
    }

    private async Task NotifyUnreadNotificationCountChangedAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var countResult = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
        if (countResult.Succeeded && countResult.Data is not null)
        {
            await _notificationNotifier.NotifyUnreadNotificationCountChangedAsync(
                userId,
                countResult.Data.UnreadCount,
                cancellationToken);
        }
    }
}
