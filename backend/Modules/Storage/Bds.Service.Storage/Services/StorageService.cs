using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.Model.Dto.Storage.Responses;
using Bds.Service.Storage.Interfaces;
using Bds.Service.Storage.UseCases.Images.Commands;

namespace Bds.Service.Storage.Services;

public sealed class StorageService(IFileStorage files) : IStorageService
{
    private const int MaxImageBytes = 5 * 1024 * 1024;

    public async Task<UploadImageResponse> UploadImageAsync(UploadImageCommand command, CancellationToken cancellationToken)
    {
        if (command.Length is <= 0 or > MaxImageBytes)
            throw AppException.BusinessRule("Ảnh phải có dung lượng từ 1 byte đến 5 MB.");

        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await command.Content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > MaxImageBytes)
                throw AppException.BusinessRule("Dung lượng ảnh không được vượt quá 5 MB.");
            await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
        }
        var bytes = buffer.GetBuffer().AsSpan(0, (int)buffer.Length);
        var extension = DetectExtension(bytes);
        var type = ContentTypeFor(extension);
        if (buffer.Length != command.Length || type != command.ContentType)
            throw AppException.BusinessRule("Nội dung ảnh không khớp với định dạng hoặc dung lượng đã khai báo.");
        buffer.Position = 0;
        var stored = await files.SaveAsync(buffer, extension, type, true, cancellationToken);
        return new(stored.Key, $"/api/v1/storage/images/{stored.Key}", stored.ContentType, stored.Length, stored.Sha256);
    }

    public async Task<(Stream Content, string ContentType)> OpenImageAsync(string key, CancellationToken cancellationToken)
    {
        var contentType = ContentTypeFor(Path.GetExtension(key));
        return (await files.OpenReadAsync(key, true, cancellationToken), contentType);
    }

    private static string DetectExtension(ReadOnlySpan<byte> data)
    {
        if (data.Length >= 3 && data[0] == 0xff && data[1] == 0xd8 && data[2] == 0xff) return ".jpg";
        if (data.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (data.Length >= 12 && data[..4].SequenceEqual("RIFF"u8) && data[8..12].SequenceEqual("WEBP"u8)) return ".webp";
        throw AppException.BusinessRule("Tệp không có định dạng ảnh JPEG, PNG hoặc WebP hợp lệ.");
    }

    private static string ContentTypeFor(string extension) => extension switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => throw AppException.NotFound("Không tìm thấy ảnh."),
    };
}
