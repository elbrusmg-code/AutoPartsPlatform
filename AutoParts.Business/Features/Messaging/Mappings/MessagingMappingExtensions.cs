using AutoParts.Business.Features.Messaging.Dtos;
using AutoParts.Core.Entities.Messaging;

namespace AutoParts.Business.Features.Messaging.Mappings;

public static class MessagingMappingExtensions
{
    public static ConversationParticipantDto ToParticipantDto(this ConversationParticipant participant)
    {
        return new ConversationParticipantDto
        {
            UserId = participant.UserId,
            LastReadAt = participant.LastReadAt
        };
    }

    public static MessageAttachmentDto ToAttachmentDto(this MessageAttachment attachment)
    {
        return new MessageAttachmentDto
        {
            Id = attachment.Id,
            FileUrl = attachment.Url,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            SizeBytes = attachment.SizeInBytes
        };
    }

    public static MessageDto ToMessageDto(this Message message)
    {
        return new MessageDto
        {
            Id = message.Id,
            ConversationId = message.ConversationId,
            SenderUserId = message.SenderUserId,
            Body = message.Body,
            MessageType = message.MessageType?.Code,
            DeliveredAt = message.DeliveredAt,
            ReadAt = message.ReadAt,
            CreatedAt = message.SentAt,
            Attachments = message.Attachments
                .Select(attachment => attachment.ToAttachmentDto())
                .ToList()
        };
    }

    public static ConversationCardDto ToConversationCardDto(
        this Conversation conversation,
        int currentUserId)
    {
        var lastMessage = conversation.Messages
            .OrderByDescending(message => message.SentAt)
            .FirstOrDefault();

        return new ConversationCardDto
        {
            Id = conversation.Id,
            ListingId = conversation.ListingId,
            ListingTitle = conversation.Listing?.Title,
            ListingSlug = conversation.Listing?.Slug,
            ListingImageUrl = conversation.Listing?.Images
                .OrderByDescending(image => image.IsMain)
                .ThenBy(image => image.DisplayOrder)
                .Select(image => image.Url)
                .FirstOrDefault(),
            StatusCode = conversation.ConversationStatusType?.Code,
            LastMessage = lastMessage?.ToMessageDto(),
            UnreadCount = conversation.Messages.Count(message =>
                message.SenderUserId != currentUserId && !message.ReadAt.HasValue),
            IsArchived = conversation.Participants.Any(participant =>
                participant.UserId == currentUserId && participant.IsArchived),
            CreatedAt = conversation.CreatedAt,
            UpdatedAt = conversation.LastMessageAt ?? conversation.UpdatedAt,
            Participants = conversation.Participants
                .OrderBy(participant => participant.UserId)
                .Select(participant => participant.ToParticipantDto())
                .ToList()
        };
    }

    public static ConversationDetailDto ToConversationDetailDto(
        this Conversation conversation,
        int currentUserId)
    {
        var card = conversation.ToConversationCardDto(currentUserId);

        return new ConversationDetailDto
        {
            Id = card.Id,
            ListingId = card.ListingId,
            ListingTitle = card.ListingTitle,
            ListingSlug = card.ListingSlug,
            ListingImageUrl = card.ListingImageUrl,
            StatusCode = card.StatusCode,
            LastMessage = card.LastMessage,
            UnreadCount = card.UnreadCount,
            CreatedAt = card.CreatedAt,
            UpdatedAt = card.UpdatedAt,
            Participants = card.Participants,
            Messages = conversation.Messages
                .OrderBy(message => message.SentAt)
                .Select(message => message.ToMessageDto())
                .ToList()
        };
    }

    public static MessageAttachment ToAttachmentEntity(
        this MessageAttachmentInputDto attachment,
        int messageId)
    {
        return new MessageAttachment
        {
            MessageId = messageId,
            Url = attachment.FileUrl.Trim(),
            FileName = attachment.FileName?.Trim(),
            ContentType = attachment.ContentType?.Trim(),
            SizeInBytes = attachment.SizeBytes,
            IsImage = attachment.ContentType?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ?? false
        };
    }
}
