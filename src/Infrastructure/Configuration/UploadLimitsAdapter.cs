#nullable enable
using Application.Abstractions.Ports;
using Microsoft.Extensions.Options;

namespace Infrastructure.Configuration;

public sealed class UploadLimitsAdapter : IUploadLimits
{
    private readonly FileStorageOptions _options;

    public UploadLimitsAdapter(IOptions<FileStorageOptions> options) => _options = options.Value;

    public long MaxFileSizeBytes => _options.MaxFileSizeBytes;

    public string[] AllowedContentTypes => _options.AllowedContentTypes;

    public int ThumbnailMaxWidth => _options.ThumbnailMaxWidth;

    public int ThumbnailMaxHeight => _options.ThumbnailMaxHeight;
}