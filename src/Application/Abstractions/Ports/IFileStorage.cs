#nullable enable
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IFileStorage
{
    // BREAKING CHANGE: removed optional parameter 'subFolder = null' before CancellationToken
    // Invariant 4.9: optional parameters before ct are prohibited
    Task<string> SaveAsync(Stream content, string fileName, string? subFolder, CancellationToken ct = default);

    Task<Stream?> OpenReadAsync(string relativePath, CancellationToken ct = default);

    Task<bool> DeleteAsync(string relativePath, CancellationToken ct = default);

    Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default);
}