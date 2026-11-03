using Bds.Model.Dto.Storage.Responses;
using Bds.Service.Storage.Interfaces;
using MediatR;

namespace Bds.Service.Storage.UseCases.Images.Commands.Handlers;

public sealed class UploadImageHandler(IStorageService storage) : IRequestHandler<UploadImageCommand, UploadImageResponse>
{
    public Task<UploadImageResponse> Handle(UploadImageCommand request, CancellationToken cancellationToken) =>
        storage.UploadImageAsync(request, cancellationToken);
}
