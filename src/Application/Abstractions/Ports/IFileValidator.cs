#nullable enable

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public sealed record FileValidationResult(bool IsValid, string? Error)
{
    public static FileValidationResult Ok() => new(true, null);

    public static FileValidationResult Fail(string error) => new(false, error);
}

public interface IFileValidator
{
    Task<FileValidationResult> ValidateAsync(
        Stream content,
        string fileName,
        string contentType,
        long length,
        CancellationToken ct = default);
}