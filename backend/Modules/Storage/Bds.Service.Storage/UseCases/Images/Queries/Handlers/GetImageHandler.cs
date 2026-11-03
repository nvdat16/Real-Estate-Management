using Bds.Service.Storage.Interfaces;
using MediatR;

namespace Bds.Service.Storage.UseCases.Images.Queries.Handlers;

public sealed class GetImageHandler(IStorageService storage) : IRequestHandler<GetImageQuery, (Stream Content, string ContentType)>
{
    public Task<(Stream Content, string ContentType)> Handle(GetImageQuery request, CancellationToken cancellationToken) =>
        storage.OpenImageAsync(request.Key, cancellationToken);
}
