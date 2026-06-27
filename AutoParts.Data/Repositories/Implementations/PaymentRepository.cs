using AutoParts.Core.Entities.Payments;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class PaymentRepository : IPaymentRepository
{
    private readonly AutoPartsDbContext _context;

    public PaymentRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<List<PaymentProvider>> GetActiveProvidersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PaymentProviders
            .AsNoTracking()
            .Where(provider => provider.IsActive)
            .OrderBy(provider => provider.DisplayOrder)
            .ThenBy(provider => provider.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentProvider?> GetProviderByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.PaymentProviders
            .AsNoTracking()
            .FirstOrDefaultAsync(provider => provider.Code == code, cancellationToken);
    }

    public async Task<PaymentTransaction?> GetTransactionByNumberAsync(
        string transactionNumber,
        CancellationToken cancellationToken = default)
    {
        return await TransactionQuery()
            .FirstOrDefaultAsync(transaction => transaction.TransactionNumber == transactionNumber, cancellationToken);
    }

    public async Task<PaymentTransaction?> GetTransactionByProviderReferenceAsync(
        string providerReference,
        CancellationToken cancellationToken = default)
    {
        return await TransactionQuery()
            .FirstOrDefaultAsync(transaction => transaction.ProviderReference == providerReference, cancellationToken);
    }

    public async Task<List<PaymentTransaction>> GetUserTransactionsAsync(
        int userId,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await TransactionQuery()
            .Where(transaction => transaction.UserId == userId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PaymentTransaction>> GetPendingTransactionsAsync(
        int take,
        CancellationToken cancellationToken = default)
    {
        return await TransactionQuery()
            .Where(transaction => transaction.StatusCode == "pending")
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PaymentTransaction>> GetTransactionsByPurposeAsync(
        string purposeType,
        int? relatedEntityId = null,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        var query = TransactionQuery()
            .Where(transaction => transaction.PurposeType == purposeType);

        if (relatedEntityId.HasValue)
        {
            query = query.Where(transaction =>
                transaction.ListingPromotionId == relatedEntityId.Value ||
                transaction.SellerSubscriptionId == relatedEntityId.Value ||
                transaction.AdCampaignId == relatedEntityId.Value);
        }

        return await query
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TransactionNumberExistsAsync(
        string transactionNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.PaymentTransactions
            .AsNoTracking()
            .AnyAsync(transaction => transaction.TransactionNumber == transactionNumber, cancellationToken);
    }

    private IQueryable<PaymentTransaction> TransactionQuery()
    {
        return _context.PaymentTransactions
            .AsNoTracking()
            .Include(transaction => transaction.PaymentProvider);
    }
}
