namespace AutoParts.Api.Common.Storage;

public class FileStorageOptions
{
    public string RootPath { get; set; } = "uploads";
    public string PublicBasePath { get; set; } = "/uploads";
    public long MaxImageSizeBytes { get; set; } = 5 * 1024 * 1024;
    public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;
}
