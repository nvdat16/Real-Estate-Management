using Bds.BuildingBlocks.Application.Models;

namespace Bds.BuildingBlocks.Application.Abstractions;

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(Stream content, string extension, string contentType, bool isPublic, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string key, bool isPublic, CancellationToken cancellationToken);
    Task DeleteAsync(string key, bool isPublic, CancellationToken cancellationToken);
}
