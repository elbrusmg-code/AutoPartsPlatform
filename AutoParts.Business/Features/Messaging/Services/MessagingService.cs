using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Messaging.Dtos;
using AutoParts.Business.Features.Messaging.Interfaces;
using AutoParts.Business.Features.Messaging.Mappings;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Messaging.Services;

public class MessagingService : IMessagingService
{
    private const string ActiveConversationStatusCode = "active";
    private const string TextMessageTypeCode = "text";
    private const string FileMessageTypeCode = "file";
    public const string SellerLocationMissingError = "Mağaza lokasiyası təyin edilməyib.";
    public const string SellerLocationForbiddenError = "Bu əməliyyat yalnız söhbətin satıcısı üçün əlçatandır.";

    private readonly IMessagingRepository _messagingRepository;
    private readonly IListingRepository _listingRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public MessagingService(
        IMessagingRepository messagingRepository,
        IListingRepository listingRepository,
        ISellerRepository sellerRepository,
        IAdminRepository adminRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer)
    {
        _messagingRepository = messagingRepository;
        _listingRepository = listingRepository;
        _sellerRepository = sellerRepository;
        _adminRepository = adminRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ServiceResult<List<ConversationCardDto>>> GetUserConversationsAsync(
        int userId,
        int take = 20,
        bool archived = false,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<List<ConversationCardDto>>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var conversations = await _messagingRepository.GetUserConversationsAsync(
            userId,
            NormalizeTake(take),
            archived,
            cancellationToken);

        var cards = conversations
            .Select(conversation => conversation.ToConversationCardDto(userId))
            .ToList();

        await EnrichConversationCardsAsync(cards, userId, cancellationToken);

        return ServiceResult<List<ConversationCardDto>>.Success(
            cards,
            _localizer["Messaging.ConversationsLoaded"]);
    }

    public async Task<ServiceResult<ConversationDetailDto>> GetConversationDetailAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var conversation = await _messagingRepository.GetConversationDetailAsync(
            conversationId,
            cancellationToken);

        if (conversation is null)
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.ConversationNotFound"]);

        if (!IsParticipant(conversation, userId))
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.InvalidParticipant"]);

        return ServiceResult<ConversationDetailDto>.Success(
            conversation.ToConversationDetailDto(userId),
            _localizer["Messaging.ConversationLoaded"]);
    }

    public async Task<ServiceResult<List<MessageDto>>> GetMessagesAsync(
        int conversationId,
        int userId,
        int take = 50,
        int? beforeMessageId = null,
        CancellationToken cancellationToken = default)
    {
        var conversation = await _messagingRepository.GetConversationDetailAsync(
            conversationId,
            cancellationToken);

        if (conversation is null)
            return ServiceResult<List<MessageDto>>.Failure(_localizer["Messaging.ConversationNotFound"]);

        if (!IsParticipant(conversation, userId))
            return ServiceResult<List<MessageDto>>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var messages = await _messagingRepository.GetMessagesAsync(
            conversationId,
            NormalizeMessageTake(take),
            beforeMessageId,
            cancellationToken);

        return ServiceResult<List<MessageDto>>.Success(
            messages.Select(message => message.ToMessageDto()).ToList(),
            _localizer["Messaging.MessagesLoaded"]);
    }

    public async Task<ServiceResult<ConversationDetailDto>> StartListingConversationAsync(
        StartListingConversationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateStartRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<ConversationDetailDto>.Failure(validationErrors);

        var listing = await _listingRepository.GetDetailByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.ListingNotFound"]);

        var sellerUserId = await ResolveSellerUserIdAsync(
            listing,
            request.SellerUserId,
            cancellationToken);

        if (!sellerUserId.HasValue || sellerUserId.Value == request.BuyerUserId)
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.InvalidParticipant"]);

        request.SellerUserId = sellerUserId.Value;

        var sellerProfileId = await ResolveSellerProfileIdAsync(
            listing,
            request.SellerUserId,
            cancellationToken);

        if (listing.SellerProfileId.HasValue && !sellerProfileId.HasValue)
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.SellerNotFound"]);

        var blockedKeywordError = await GetBlockedKeywordErrorAsync(
            request.InitialMessage,
            cancellationToken);
        if (blockedKeywordError is not null)
            return ServiceResult<ConversationDetailDto>.Failure(blockedKeywordError);

        var existingConversation = await _messagingRepository.GetListingConversationAsync(
            request.ListingId,
            request.BuyerUserId,
            request.SellerUserId,
            cancellationToken);

        if (existingConversation is not null)
        {
            try
            {
                await SendMessageInternalAsync(
                    existingConversation.Id,
                    request.BuyerUserId,
                    request.InitialMessage,
                    request.Attachments,
                    cancellationToken);
            }
            catch
            {
                return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.SendFailed"]);
            }

            var existingDetail = await _messagingRepository.GetConversationDetailAsync(
                existingConversation.Id,
                cancellationToken);

            if (existingDetail is null)
                return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.ConversationNotFound"]);

            return ServiceResult<ConversationDetailDto>.Success(
                existingDetail.ToConversationDetailDto(request.BuyerUserId),
                _localizer["Messaging.ConversationStarted"]);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var activeStatusId = await GetConversationStatusTypeIdAsync(cancellationToken);
            if (!activeStatusId.HasValue)
                throw new InvalidOperationException("Conversation status type was not found.");

            var now = DateTime.UtcNow;
            var conversation = new Conversation
            {
                BuyerUserId = request.BuyerUserId,
                SellerUserId = request.SellerUserId,
                SellerProfileId = sellerProfileId,
                ListingId = request.ListingId,
                ConversationStatusTypeId = activeStatusId.Value,
                Subject = listing.Title,
                LastMessageAt = now
            };

            await _unitOfWork.Repository<Conversation>().AddAsync(conversation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.Repository<ConversationParticipant>().AddRangeAsync(new[]
            {
                new ConversationParticipant
                {
                    ConversationId = conversation.Id,
                    UserId = request.BuyerUserId,
                    JoinedAt = now
                },
                new ConversationParticipant
                {
                    ConversationId = conversation.Id,
                    UserId = request.SellerUserId,
                    JoinedAt = now
                }
            }, cancellationToken);

            await SendMessageInternalAsync(
                conversation.Id,
                request.BuyerUserId,
                request.InitialMessage,
                request.Attachments,
                cancellationToken,
                saveImmediately: false);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var detail = await _messagingRepository.GetConversationDetailAsync(
                conversation.Id,
                cancellationToken);

            if (detail is null)
                return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.ConversationNotFound"]);

            return ServiceResult<ConversationDetailDto>.Success(
                detail.ToConversationDetailDto(request.BuyerUserId),
                _localizer["Messaging.ConversationStarted"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<ConversationDetailDto>.Failure(_localizer["Messaging.SendFailed"]);
        }
    }

    public async Task<ServiceResult<MessageDto>> SendMessageAsync(
        SendMessageRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateSendRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<MessageDto>.Failure(validationErrors);

        var conversation = await _messagingRepository.GetConversationDetailAsync(
            request.ConversationId,
            cancellationToken);

        if (conversation is null)
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.ConversationNotFound"]);

        if (!IsParticipant(conversation, request.SenderUserId))
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var blockedKeywordError = await GetBlockedKeywordErrorAsync(
            request.Body,
            cancellationToken);
        if (blockedKeywordError is not null)
            return ServiceResult<MessageDto>.Failure(blockedKeywordError);

        try
        {
            var message = await SendMessageInternalAsync(
                request.ConversationId,
                request.SenderUserId,
                request.Body,
                request.Attachments,
                cancellationToken);

            var reloadedMessage = await _unitOfWork.Repository<Message>()
                .Query()
                .AsNoTracking()
                .Include(item => item.MessageType)
                .Include(item => item.Attachments)
                .FirstOrDefaultAsync(item => item.Id == message.Id, cancellationToken);

            return ServiceResult<MessageDto>.Success(
                (reloadedMessage ?? message).ToMessageDto(),
                _localizer["Messaging.MessageSent"]);
        }
        catch
        {
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.SendFailed"]);
        }
    }

    public async Task<ServiceResult<MessageDto>> ShareSellerLocationAsync(
        int conversationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (conversationId <= 0 || userId <= 0)
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var conversation = await _messagingRepository.GetConversationDetailAsync(
            conversationId,
            cancellationToken);

        if (conversation is null)
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.ConversationNotFound"]);

        if (!IsParticipant(conversation, userId) || conversation.SellerUserId != userId)
            return ServiceResult<MessageDto>.Failure(SellerLocationForbiddenError);

        var sellerProfile = conversation.SellerProfile;
        if (sellerProfile is null && conversation.SellerProfileId.HasValue)
        {
            sellerProfile = await _sellerRepository.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    seller => seller.Id == conversation.SellerProfileId.Value,
                    cancellationToken);
        }

        if (sellerProfile is null ||
            sellerProfile.OwnerUserId != userId ||
            !sellerProfile.Latitude.HasValue ||
            !sellerProfile.Longitude.HasValue)
        {
            return ServiceResult<MessageDto>.Failure(SellerLocationMissingError);
        }

        var body = CreateSellerLocationMessage(
            sellerProfile.Latitude.Value,
            sellerProfile.Longitude.Value);

        try
        {
            var message = await SendMessageInternalAsync(
                conversationId,
                userId,
                body,
                attachments: null,
                cancellationToken);

            var reloadedMessage = await _unitOfWork.Repository<Message>()
                .Query()
                .AsNoTracking()
                .Include(item => item.MessageType)
                .Include(item => item.Attachments)
                .FirstOrDefaultAsync(item => item.Id == message.Id, cancellationToken);

            return ServiceResult<MessageDto>.Success(
                (reloadedMessage ?? message).ToMessageDto(),
                _localizer["Messaging.MessageSent"]);
        }
        catch
        {
            return ServiceResult<MessageDto>.Failure(_localizer["Messaging.SendFailed"]);
        }
    }

    public async Task<ServiceResult<bool>> MarkAsReadAsync(
        MarkConversationReadRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.ConversationId <= 0 || request.UserId <= 0)
            return ServiceResult<bool>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var conversation = await LoadTrackedConversationAsync(request.ConversationId, cancellationToken);

        if (conversation is null)
            return ServiceResult<bool>.Failure(_localizer["Messaging.ConversationNotFound"]);

        var participant = conversation.Participants
            .FirstOrDefault(item => item.UserId == request.UserId);

        if (participant is null)
            return ServiceResult<bool>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var now = DateTime.UtcNow;
        participant.LastReadAt = now;

        foreach (var message in conversation.Messages.Where(message =>
            message.SenderUserId != request.UserId && !message.ReadAt.HasValue))
        {
            message.ReadAt = now;
            _unitOfWork.Repository<Message>().Update(message);
        }

        _unitOfWork.Repository<ConversationParticipant>().Update(participant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Messaging.MarkedAsRead"]);
    }

    public async Task<ServiceResult<bool>> SetArchivedAsync(
        int conversationId,
        int userId,
        bool isArchived,
        CancellationToken cancellationToken = default)
    {
        if (conversationId <= 0 || userId <= 0)
            return ServiceResult<bool>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var conversation = await LoadTrackedConversationAsync(conversationId, cancellationToken);

        if (conversation is null)
            return ServiceResult<bool>.Failure(_localizer["Messaging.ConversationNotFound"]);

        var participant = conversation.Participants
            .FirstOrDefault(item => item.UserId == userId);

        if (participant is null)
            return ServiceResult<bool>.Failure(_localizer["Messaging.InvalidParticipant"]);

        participant.IsArchived = isArchived;

        if (conversation.BuyerUserId == userId)
            conversation.IsBuyerArchived = isArchived;

        if (conversation.SellerUserId == userId)
            conversation.IsSellerArchived = isArchived;

        conversation.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Repository<ConversationParticipant>().Update(participant);
        _unitOfWork.Repository<Conversation>().Update(conversation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Messaging.ConversationsLoaded"]);
    }

    public async Task<ServiceResult<UnreadCountDto>> GetUnreadCountAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<UnreadCountDto>.Failure(_localizer["Messaging.InvalidParticipant"]);

        var count = await _messagingRepository.GetUnreadCountAsync(userId, cancellationToken);

        return ServiceResult<UnreadCountDto>.Success(
            new UnreadCountDto
            {
                UserId = userId,
                Count = count
            },
            _localizer["Messaging.UnreadCountLoaded"]);
    }

    private async Task<Message> SendMessageInternalAsync(
        int conversationId,
        int senderUserId,
        string? body,
        IEnumerable<MessageAttachmentInputDto>? attachments,
        CancellationToken cancellationToken,
        bool saveImmediately = true)
    {
        var normalizedAttachments = NormalizeAttachments(attachments);
        var messageTypeId = await GetMessageTypeIdAsync(
            HasText(body) ? TextMessageTypeCode : FileMessageTypeCode,
            cancellationToken);

        if (!messageTypeId.HasValue)
            throw new InvalidOperationException("Message type was not found.");

        var now = DateTime.UtcNow;
        var message = new Message
        {
            ConversationId = conversationId,
            SenderUserId = senderUserId,
            MessageTypeId = messageTypeId.Value,
            Body = body?.Trim(),
            SentAt = now,
            DeliveredAt = now
        };

        await _unitOfWork.Repository<Message>().AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (normalizedAttachments.Count > 0)
        {
            var entities = normalizedAttachments
                .Select(attachment => attachment.ToAttachmentEntity(message.Id))
                .ToList();

            await _unitOfWork.Repository<MessageAttachment>().AddRangeAsync(entities, cancellationToken);
        }

        var conversation = await _unitOfWork.Repository<Conversation>()
            .GetByIdAsync(conversationId, cancellationToken);

        if (conversation is not null)
        {
            conversation.LastMessageAt = now;
            conversation.LastMessagePreview = CreatePreview(body, normalizedAttachments.Count);
            _unitOfWork.Repository<Conversation>().Update(conversation);
        }

        if (saveImmediately)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        return message;
    }

    private async Task EnrichConversationCardsAsync(
        IReadOnlyList<ConversationCardDto> cards,
        int currentUserId,
        CancellationToken cancellationToken)
    {
        var conversationIds = cards
            .Select(card => card.Id)
            .Distinct()
            .ToList();

        if (conversationIds.Count == 0)
            return;

        var messages = await _unitOfWork.Repository<Message>()
            .Query()
            .AsNoTracking()
            .Include(message => message.MessageType)
            .Include(message => message.Attachments)
            .Where(message => conversationIds.Contains(message.ConversationId))
            .ToListAsync(cancellationToken);

        var lastMessages = messages
            .GroupBy(message => message.ConversationId)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(message => message.SentAt).First());

        var unreadCounts = messages
            .Where(message => message.SenderUserId != currentUserId && !message.ReadAt.HasValue)
            .GroupBy(message => message.ConversationId)
            .ToDictionary(group => group.Key, group => group.Count());

        foreach (var card in cards)
        {
            if (lastMessages.TryGetValue(card.Id, out var lastMessage))
                card.LastMessage = lastMessage.ToMessageDto();

            card.UnreadCount = unreadCounts.TryGetValue(card.Id, out var unreadCount)
                ? unreadCount
                : 0;
        }
    }

    private async Task<Conversation?> LoadTrackedConversationAsync(
        int conversationId,
        CancellationToken cancellationToken)
    {
        if (conversationId <= 0)
            return null;

        return await _unitOfWork.Repository<Conversation>()
            .Query()
            .Include(conversation => conversation.Participants)
            .Include(conversation => conversation.Messages)
            .FirstOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);
    }

    private async Task<int?> ResolveSellerProfileIdAsync(
        Listing listing,
        int sellerUserId,
        CancellationToken cancellationToken)
    {
        if (!listing.SellerProfileId.HasValue)
            return null;

        var seller = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(item => item.Id == listing.SellerProfileId.Value, cancellationToken);

        if (seller is null)
            return null;

        if (seller.OwnerUserId.HasValue && seller.OwnerUserId.Value != sellerUserId)
            return null;

        return seller.Id;
    }

    private async Task<int?> GetConversationStatusTypeIdAsync(CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<ConversationStatusType>()
            .Query()
            .AsNoTracking()
            .Where(status => status.Code == ActiveConversationStatusCode && status.IsActive)
            .Select(status => (int?)status.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<int?> GetMessageTypeIdAsync(
        string code,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<MessageType>()
            .Query()
            .AsNoTracking()
            .Where(type => type.Code == code && type.IsActive)
            .Select(type => (int?)type.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private List<string> ValidateStartRequest(StartListingConversationRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.ListingId <= 0)
            errors.Add(_localizer["Messaging.ListingNotFound"]);

        if (request.BuyerUserId <= 0)
            errors.Add(_localizer["Messaging.InvalidParticipant"]);

        if (!HasMessageContent(request.InitialMessage, request.Attachments))
            errors.Add(_localizer["Messaging.MessageRequired"]);

        return errors;
    }

    private async Task<int?> ResolveSellerUserIdAsync(
        Listing listing,
        int requestedSellerUserId,
        CancellationToken cancellationToken)
    {
        if (requestedSellerUserId > 0)
        {
            if (listing.OwnerUserId.HasValue && listing.OwnerUserId.Value == requestedSellerUserId)
                return requestedSellerUserId;

            if (listing.SellerProfileId.HasValue)
            {
                var seller = await _sellerRepository.GetQueryable()
                    .FirstOrDefaultAsync(item => item.Id == listing.SellerProfileId.Value, cancellationToken);

                if (seller?.OwnerUserId == requestedSellerUserId)
                    return requestedSellerUserId;
            }

            return null;
        }

        if (listing.OwnerUserId.HasValue)
            return listing.OwnerUserId.Value;

        if (!listing.SellerProfileId.HasValue)
            return null;

        var profile = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(item => item.Id == listing.SellerProfileId.Value, cancellationToken);

        return profile?.OwnerUserId;
    }

    private List<string> ValidateSendRequest(SendMessageRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.ConversationId <= 0 || request.SenderUserId <= 0)
            errors.Add(_localizer["Messaging.InvalidParticipant"]);

        if (!HasMessageContent(request.Body, request.Attachments))
            errors.Add(_localizer["Messaging.MessageRequired"]);

        return errors;
    }

    private static bool IsParticipant(Conversation conversation, int userId)
    {
        return userId > 0 &&
            (conversation.BuyerUserId == userId ||
                conversation.SellerUserId == userId ||
                conversation.Participants.Any(participant => participant.UserId == userId));
    }

    private static bool HasMessageContent(
        string? body,
        IEnumerable<MessageAttachmentInputDto>? attachments)
    {
        return HasText(body) || NormalizeAttachments(attachments).Count > 0;
    }

    private static bool HasText(string? body)
    {
        return !string.IsNullOrWhiteSpace(body);
    }

    private static List<MessageAttachmentInputDto> NormalizeAttachments(
        IEnumerable<MessageAttachmentInputDto>? attachments)
    {
        return attachments?
            .Where(attachment => attachment is not null && !string.IsNullOrWhiteSpace(attachment.FileUrl))
            .ToList() ?? new List<MessageAttachmentInputDto>();
    }

    private static string CreatePreview(string? body, int attachmentCount)
    {
        if (!string.IsNullOrWhiteSpace(body))
        {
            var value = body.Trim();
            return value.Length <= 120 ? value : value[..120];
        }

        return attachmentCount > 0 ? "Attachment" : string.Empty;
    }

    private static string CreateSellerLocationMessage(decimal latitude, decimal longitude)
    {
        return string.Create(
            System.Globalization.CultureInfo.InvariantCulture,
            $"📍 Mağaza lokasiyası: https://www.google.com/maps?q={latitude},{longitude}");
    }

    private async Task<string?> GetBlockedKeywordErrorAsync(
        string? body,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(body))
            return null;

        var normalizedBody = body.Trim().ToUpperInvariant();
        var keywords = await _adminRepository.GetActiveBlockedKeywordsAsync("message", cancellationToken);
        var matchedKeyword = keywords.FirstOrDefault(keyword =>
        {
            var normalizedKeyword = !string.IsNullOrWhiteSpace(keyword.NormalizedKeyword)
                ? keyword.NormalizedKeyword
                : keyword.Keyword;

            return !string.IsNullOrWhiteSpace(normalizedKeyword) &&
                normalizedBody.Contains(normalizedKeyword.Trim().ToUpperInvariant(), StringComparison.Ordinal);
        });

        return matchedKeyword is null
            ? null
            : $"Mesaj qadağan edilmiş söz ehtiva edir: {matchedKeyword.Keyword}.";
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 20;

        return take > 50 ? 50 : take;
    }

    private static int NormalizeMessageTake(int take)
    {
        if (take < 1)
            return 50;

        return take > 100 ? 100 : take;
    }
}
