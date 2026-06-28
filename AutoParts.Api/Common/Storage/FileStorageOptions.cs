namespace AutoParts.Api.Common.Storage;

public class FileStorageOptions
{
    public string Provider { get; set; } = "Local";

    public string RootPath { get; set; } = "uploads";
    public string PublicBasePath { get; set; } = "/uploads";

    public long MaxImageSizeBytes { get; set; } = 5 * 1024 * 1024;
    public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;

    public S3StorageOptions S3 { get; set; } = new();
    public ImageOptimizationOptions ImageOptimization { get; set; } = new();
}

public class S3StorageOptions
{
    public string ServiceUrl { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string PublicBaseUrl { get; set; } = string.Empty;
    public string Region { get; set; } = "auto";
    public bool ForcePathStyle { get; set; } = true;
}

public class ImageOptimizationOptions
{
    public bool Enabled { get; set; } = true;
    public int MaxWidth { get; set; } = 1600;
    public int MaxHeight { get; set; } = 1600;
    public int JpegQuality { get; set; } = 82;
    public int WebpQuality { get; set; } = 80;
    public bool ConvertToWebp { get; set; } = true;
}
