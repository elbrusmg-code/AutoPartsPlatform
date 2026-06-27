namespace AutoParts.Business.Features.Messaging.Dtos;

public class ConversationDetailDto : ConversationCardDto
{
    public List<MessageDto> Messages { get; set; } = new();
}
