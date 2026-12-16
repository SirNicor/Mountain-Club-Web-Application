namespace Infrastructure.Configuration;

public sealed class FileStorageOptions
{
    public string RootPath { get; set; } = "wwwroot/uploads";

    public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;

    public string[] AllowedContentTypes { get; set; } = new[] { "image/jpeg", "image/png", "image/webp" };

    public int ThumbnailMaxWidth { get; set; } = 400;

    public int ThumbnailMaxHeight { get; set; } = 400;
}