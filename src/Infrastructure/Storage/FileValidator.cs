#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Infrastructure.Storage;

public sealed class FileValidator : IFileValidator
{
    private readonly FileStorageOptions _options;

    public FileValidator(IOptions<FileStorageOptions> options) => _options = options.Value;

    public async Task<FileValidationResult> ValidateAsync(Stream content, string fileName, string contentType, long length, CancellationToken ct = default)
    {
        if (length <= 0) return FileValidationResult.Fail("Пустой файл.");
        if (length > _options.MaxFileSizeBytes) return FileValidationResult.Fail("Файл превышает допустимый размер.");
        if (!_options.AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            return FileValidationResult.Fail("Недопустимый тип файла.");
        if (!content.CanSeek) return FileValidationResult.Fail("Поток не поддерживает проверку сигнатуры.");

        var header = new byte[12];
        var originalPosition = content.Position;
        var read = await content.ReadAsync(header.AsMemory(0, 12), ct);
        content.Position = originalPosition;
        if (read < 12) return FileValidationResult.Fail("Файл слишком короткий для проверки сигнатуры.");

        var matches = contentType.ToLowerInvariant() switch
        {
            "image/jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            "image/png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            "image/webp" => header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            "image/gif" => header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38,
            _ => false
        };

        return matches ? FileValidationResult.Ok() : FileValidationResult.Fail("Сигнатура содержимого не соответствует заявленному типу.");
    }
}