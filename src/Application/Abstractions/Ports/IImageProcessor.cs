#nullable enable

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public sealed record ImageDimensions(int Width, int Height);

public interface IImageProcessor
{
    Task<ImageDimensions> GetDimensionsAsync(Stream source, CancellationToken ct = default);

    Task<Stream> ResizeAsync(Stream source, int maxWidth, int maxHeight, CancellationToken ct = default);
}