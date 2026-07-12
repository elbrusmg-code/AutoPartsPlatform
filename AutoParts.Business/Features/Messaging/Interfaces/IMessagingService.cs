using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Messaging.Dtos;

namespace AutoParts.Business.Features.Messaging.Interfaces;

public interface IMessagingService
{
    Task<ServiceResult<List<ConversationCardDto>>> GetUserConversationsAsync(
        int userId,
        int take = 20,
        bool archived = false,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ConversationDetailDto>> GetConversationDetailAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<MessageDto>>> GetMessagesAsync(
        int conversationId,
        int userId,
        int take = 50,
        int? beforeMessageId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ConversationDetailDto>> StartListingConversationAsync(
        StartListingConversationRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<MessageDto>> SendMessageAsync(
        SendMessageRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<MessageDto>> ShareSellerLocationAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> MarkAsReadAsync(
        MarkConversationReadRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> SetArchivedAsync(
        int conversationId,
        int userId,
        bool isArchived,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<UnreadCountDto>> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default);
}
