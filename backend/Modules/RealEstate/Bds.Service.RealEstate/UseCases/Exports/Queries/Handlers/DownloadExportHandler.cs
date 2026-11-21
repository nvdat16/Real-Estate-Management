using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries.Handlers;

public sealed class DownloadExportHandler(IExportService service) : IRequestHandler<DownloadExportQuery, PrivateDocument>
{
    public Task<PrivateDocument> Handle(DownloadExportQuery request, CancellationToken ct) => service.DownloadAsync(request.Id, request.Actor, ct);
}
