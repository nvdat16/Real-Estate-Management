using System.Security.Cryptography;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace Bds.Tests.Unit.Storage;

public sealed class LocalFileStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"bds-storage-{Guid.NewGuid():N}");
    private LocalFileStorage CreateStorage() => new(Options.Create(new StorageOptions { RootPath = _root }));

    [Fact]
    public async Task Saved_private_file_preserves_content_and_hash_and_is_not_public()
    {
        var storage = CreateStorage();
        var bytes = "private contract"u8.ToArray();
        var file = await storage.SaveAsync(new MemoryStream(bytes), ".pdf", "application/pdf", false, default);

        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(bytes)), file.Sha256);
        Assert.Equal(bytes.Length, file.Length);
        await using var content = await storage.OpenReadAsync(file.Key, false, default);
        using var result = new MemoryStream();
        await content.CopyToAsync(result);
        Assert.Equal(bytes, result.ToArray());
        await Assert.ThrowsAsync<AppException>(() => storage.OpenReadAsync(file.Key, true, default));
    }

    [Theory]
    [InlineData("../secret")]
    [InlineData("/etc/passwd")]
    [InlineData("../../../App_Data/keys/key.xml")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa.png/../../private")]
    public async Task File_operations_reject_paths_outside_generated_keys(string key)
    {
        var storage = CreateStorage();
        await Assert.ThrowsAsync<AppException>(() => storage.OpenReadAsync(key, true, default));
        await Assert.ThrowsAsync<AppException>(() => storage.DeleteAsync(key, true, default));
    }

    [Fact]
    public async Task Delete_only_removes_requested_file()
    {
        var storage = CreateStorage();
        var first = await storage.SaveAsync(new MemoryStream([1]), ".pdf", "application/pdf", false, default);
        var second = await storage.SaveAsync(new MemoryStream([2]), ".pdf", "application/pdf", false, default);
        await storage.DeleteAsync(first.Key, false, default);
        await Assert.ThrowsAsync<AppException>(() => storage.OpenReadAsync(first.Key, false, default));
        await using var remaining = await storage.OpenReadAsync(second.Key, false, default);
        Assert.Equal(2, remaining.ReadByte());
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
