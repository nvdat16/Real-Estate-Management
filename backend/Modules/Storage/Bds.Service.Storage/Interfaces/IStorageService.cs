using Bds.Model.Dto.Storage.Responses;
using Bds.Service.Storage.UseCases.Images.Commands;

namespace Bds.Service.Storage.Interfaces;

public interface IStorageService
{
    Task<UploadImageResponse> UploadImageAsync(UploadImageCommand command, CancellationToken cancellationToken);
    Task<(Stream Content, string ContentType)> OpenImageAsync(string key, CancellationToken cancellationToken);
}
