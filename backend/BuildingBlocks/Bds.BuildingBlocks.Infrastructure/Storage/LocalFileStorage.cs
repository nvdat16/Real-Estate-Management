using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Microsoft.Extensions.Options;

namespace Bds.BuildingBlocks.Infrastructure.Storage;

public sealed partial class LocalFileStorage(IOptions<StorageOptions> options) : IFileStorage
{
    public async Task<StoredFile> SaveAsync(Stream content, string extension, string contentType, bool isPublic, CancellationToken cancellationToken)
    {
        extension = extension.ToLowerInvariant();
        if (!Regex.IsMatch(extension, @"^\.[a-z0-9]{1,10}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Invalid file extension.", nameof(extension));

        var key = $"{Guid.NewGuid():N}{extension}";
        var path = GetPath(key, isPublic);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        try
        {
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 81920, true);
            await content.CopyToAsync(output, cancellationToken);
            var length = output.Length;
            output.Position = 0;
            var hash = await SHA256.HashDataAsync(output, cancellationToken);
            return new StoredFile(key, contentType, length, Convert.ToHexStringLower(hash));
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public Task<Stream> OpenReadAsync(string key, bool isPublic, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = GetPath(key, isPublic);
        try
        {
            return Task.FromResult<Stream>(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true));
        }
        catch (FileNotFoundException) { throw AppException.NotFound("Không tìm thấy tệp."); }
        catch (DirectoryNotFoundException) { throw AppException.NotFound("Không tìm thấy tệp."); }
    }

    public Task DeleteAsync(string key, bool isPublic, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(GetPath(key, isPublic));
        return Task.CompletedTask;
    }

    private string GetPath(string key, bool isPublic)
    {
        if (!FileKeyPattern().IsMatch(key))
            throw AppException.NotFound("Không tìm thấy tệp.");
        return Path.Combine(Path.GetFullPath(options.Value.RootPath), isPublic ? "public" : "private", key);
    }

    [GeneratedRegex(@"\A[a-f0-9]{32}\.[a-z0-9]{1,10}\z", RegexOptions.CultureInvariant)]
    private static partial Regex FileKeyPattern();
}
