using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Infrastructure.Storage;
using Bds.Service.Storage.Services;
using Bds.Service.Storage.UseCases.Images.Commands;
using Microsoft.Extensions.Options;

namespace Bds.Tests.Unit.Storage;

public sealed class StorageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"bds-image-{Guid.NewGuid():N}");
    private StorageService CreateService() => new(new LocalFileStorage(Options.Create(new StorageOptions { RootPath = _root })));
    private static byte[] Png() => Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");

    [Fact]
    public async Task Uploaded_image_can_be_read_back()
    {
        var service = CreateService();
        var bytes = Png();
        var response = await service.UploadImageAsync(new(new MemoryStream(bytes), bytes.Length, "image/png"), default);
        Assert.EndsWith(".png", response.Key);
        var (stream, type) = await service.OpenImageAsync(response.Key, default);
        await using var content = stream;
        using var result = new MemoryStream();
        await content.CopyToAsync(result);
        Assert.Equal("image/png", type);
        Assert.Equal(bytes, result.ToArray());
    }

    [Theory]
    [InlineData("image/jpeg", false)]
    [InlineData("image/svg+xml", false)]
    [InlineData("image/png", true)]
    public async Task Mismatched_type_or_size_is_rejected_without_saving(string type, bool wrongSize)
    {
        var bytes = Png();
        var service = CreateService();
        await Assert.ThrowsAsync<AppException>(() => service.UploadImageAsync(
            new(new MemoryStream(bytes), bytes.Length + (wrongSize ? 1 : 0), type), default));
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public async Task Forged_image_is_rejected()
    {
        var bytes = "<script>alert(1)</script>"u8.ToArray();
        await Assert.ThrowsAsync<AppException>(() => CreateService().UploadImageAsync(
            new(new MemoryStream(bytes), bytes.Length, "image/png"), default));
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public async Task Actual_size_limit_cannot_be_bypassed_by_declared_length()
    {
        var bytes = new byte[5 * 1024 * 1024 + 1];
        Png().CopyTo(bytes, 0);
        await Assert.ThrowsAsync<AppException>(() => CreateService().UploadImageAsync(
            new(new MemoryStream(bytes), 100, "image/png"), default));
        Assert.False(Directory.Exists(_root));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
