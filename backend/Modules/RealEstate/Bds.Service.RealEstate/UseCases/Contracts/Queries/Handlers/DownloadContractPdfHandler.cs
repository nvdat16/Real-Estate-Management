using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Queries.Handlers;

public sealed class DownloadContractPdfHandler(IContractService service) : IRequestHandler<DownloadContractPdfQuery, PrivateDocument>
{
    public Task<PrivateDocument> Handle(DownloadContractPdfQuery request, CancellationToken ct) => service.DownloadAsync(request.Id, request.Actor, ct);
}
