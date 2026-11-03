using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries.Handlers;

public sealed class DownloadKycDocumentHandler(IKycService service) : IRequestHandler<DownloadKycDocumentQuery, PrivateDocument>
{
    public Task<PrivateDocument> Handle(DownloadKycDocumentQuery request, CancellationToken ct) => service.DownloadAsync(request.Id, request.Actor, ct);
}
