using AutoParts.Core.Entities.Messaging;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IMessagingRepository
{
    Task<Conversation?> GetConversationDetailAsync(int conversationId, CancellationToken cancellationToken = default);

    Task<Conversation?> GetListingConversationAsync(int listingId, int buyerUserId, int sellerUserId, CancellationToken cancellationToken = default);

    Task<List<Conversation>> GetUserConversationsAsync(
        int userId,
        int take,
        bool archived = false,
        CancellationToken cancellationToken = default);

    Task<List<Message>> GetMessagesAsync(
        int conversationId,
        int take,
        int? beforeMessageId = null,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);
}
