using AutoParts.Core.Entities.Payments;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IPaymentRepository
{
    Task<List<PaymentProvider>> GetActiveProvidersAsync(CancellationToken cancellationToken = default);

    Task<PaymentProvider?> GetProviderByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<PaymentTransaction?> GetTransactionByNumberAsync(
        string transactionNumber,
        CancellationToken cancellationToken = default);

    Task<PaymentTransaction?> GetTransactionByProviderReferenceAsync(
        string providerReference,
        CancellationToken cancellationToken = default);

    Task<List<PaymentTransaction>> GetUserTransactionsAsync(
        int userId,
        int take,
        CancellationToken cancellationToken = default);

    Task<List<PaymentTransaction>> GetPendingTransactionsAsync(
        int take,
        CancellationToken cancellationToken = default);

    Task<List<PaymentTransaction>> GetTransactionsByPurposeAsync(
        string purposeType,
        int? relatedEntityId = null,
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<bool> TransactionNumberExistsAsync(
        string transactionNumber,
        CancellationToken cancellationToken = default);
}
