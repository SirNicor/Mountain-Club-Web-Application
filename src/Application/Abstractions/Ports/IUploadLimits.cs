#nullable enable
namespace Application.Abstractions.Ports;

public interface IUploadLimits
{
    long MaxFileSizeBytes { get; }

    string[] AllowedContentTypes { get; }

    int ThumbnailMaxWidth { get; }

    int ThumbnailMaxHeight { get; }
}