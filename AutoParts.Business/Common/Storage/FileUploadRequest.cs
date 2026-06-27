namespace AutoParts.Business.Common.Storage;

public class FileUploadRequest
{
    public Stream Content { get; set; } = Stream.Null;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string Scope { get; set; } = string.Empty;
}
