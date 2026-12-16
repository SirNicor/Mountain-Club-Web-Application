#nullable enable
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Domain.Exceptions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace Infrastructure.Storage;

public sealed class ImageSharpProcessor : IImageProcessor
{
    public async Task<ImageDimensions> GetDimensionsAsync(Stream source, CancellationToken ct = default)
    {
        var info = await Image.IdentifyAsync(source, ct);
        if (info is null) throw new BusinessException("Не удалось определить размеры изображения.");
        return new ImageDimensions(info.Width, info.Height);
    }

    public async Task<Stream> ResizeAsync(Stream source, int maxWidth, int maxHeight, CancellationToken ct = default)
    {
        using var image = await Image.LoadAsync(source, ct);
        var format = image.Metadata.DecodedImageFormat ?? JpegFormat.Instance;
        image.Mutate(ctx => ctx.Resize(new ResizeOptions
        {
            Mode = ResizeMode.Max,
            Size = new Size(maxWidth, maxHeight)
        }));
        var output = new MemoryStream();
        await image.SaveAsync(output, format, ct);
        output.Position = 0;
        return output;
    }
}