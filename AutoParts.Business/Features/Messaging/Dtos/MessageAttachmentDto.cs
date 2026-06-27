namespace AutoParts.Business.Features.Messaging.Dtos;

public class MessageAttachmentDto
{
    public int Id { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? SizeBytes { get; set; }
}
