using AutoParts.Core.Entities.Messaging;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class MessagingRepository : IMessagingRepository
{
    private readonly AutoPartsDbContext _context;

    public MessagingRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetConversationDetailAsync(int conversationId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.ConversationStatusType)
            .Include(conversation => conversation.SellerProfile)
            .Include(conversation => conversation.Listing)
            .Include(conversation => conversation.PartRequest)
            .Include(conversation => conversation.SellerOffer)
            .Include(conversation => conversation.Participants)
            .Include(conversation => conversation.Messages)
                .ThenInclude(message => message.MessageType)
            .Include(conversation => conversation.Messages)
                .ThenInclude(message => message.Attachments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);
    }

    public async Task<Conversation?> GetListingConversationAsync(int listingId, int buyerUserId, int sellerUserId, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.Participants)
            .Include(conversation => conversation.ConversationStatusType)
            .AsSplitQuery()
            .FirstOrDefaultAsync(
                conversation => conversation.ListingId == listingId &&
                    conversation.BuyerUserId == buyerUserId &&
                    conversation.SellerUserId == sellerUserId,
                cancellationToken);
    }

    public async Task<List<Conversation>> GetUserConversationsAsync(
        int userId,
        int take,
        bool archived = false,
        CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.ConversationStatusType)
            .Include(conversation => conversation.Listing)
            .Include(conversation => conversation.SellerProfile)
            .Include(conversation => conversation.Participants)
            .AsSplitQuery()
            .Where(conversation =>
                conversation.Participants.Any(participant =>
                    participant.UserId == userId &&
                    participant.IsArchived == archived))
            .OrderByDescending(conversation => conversation.LastMessageAt ?? conversation.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Message>> GetMessagesAsync(
        int conversationId,
        int take,
        int? beforeMessageId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Messages
            .AsNoTracking()
            .Include(message => message.MessageType)
            .Include(message => message.Attachments)
            .AsSplitQuery()
            .Where(message => message.ConversationId == conversationId);

        if (beforeMessageId.HasValue)
        {
            var beforeMessage = await _context.Messages
                .AsNoTracking()
                .Where(message =>
                    message.ConversationId == conversationId &&
                    message.Id == beforeMessageId.Value)
                .Select(message => new { message.Id, message.SentAt })
                .FirstOrDefaultAsync(cancellationToken);

            if (beforeMessage is null)
                return [];

            query = query.Where(message =>
                message.SentAt < beforeMessage.SentAt ||
                (message.SentAt == beforeMessage.SentAt && message.Id < beforeMessage.Id));
        }

        var page = await query
            .OrderByDescending(message => message.SentAt)
            .ThenByDescending(message => message.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

        return page
            .OrderBy(message => message.SentAt)
            .ThenBy(message => message.Id)
            .ToList();
    }

    public async Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Messages
            .AsNoTracking()
            .CountAsync(
                message => message.SenderUserId != userId &&
                    message.ReadAt == null &&
                    message.Conversation.Participants.Any(participant =>
                        participant.UserId == userId &&
                        !participant.IsArchived),
                cancellationToken);
    }
}
