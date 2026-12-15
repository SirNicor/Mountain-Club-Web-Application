#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Infrastructure.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IOptions<FileStorageOptions> options)
    {
        _rootPath = options.Value.RootPath;
        if (!Directory.Exists(_rootPath)) Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream content, string fileName, string? subFolder, CancellationToken ct = default)
    {
        var relative = Path.Combine(subFolder ?? string.Empty, $"{Guid.NewGuid()}_{fileName}");
        var full = Path.Combine(_rootPath, relative);
        var dir = Path.GetDirectoryName(full)!;
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        await using var fs = new FileStream(full, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fs, ct);
        return relative.Replace('\\', '/');
    }

    public Task<Stream?> OpenReadAsync(string relativePath, CancellationToken ct = default)
    {
        var full = Path.Combine(_rootPath, relativePath);
        if (!File.Exists(full)) return Task.FromResult<Stream?>(null);
        return Task.FromResult<Stream?>(new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    public Task<bool> DeleteAsync(string relativePath, CancellationToken ct = default)
    {
        var full = Path.Combine(_rootPath, relativePath);
        if (!File.Exists(full)) return Task.FromResult(false);
        File.Delete(full);
        return Task.FromResult(true);
    }

    public Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default)
    {
        var full = Path.Combine(_rootPath, relativePath);
        return Task.FromResult(File.Exists(full));
    }
}