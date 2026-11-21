using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Imports.Queries.Handlers;

public sealed class DownloadImportTemplateHandler(IImportService service) : IRequestHandler<DownloadImportTemplateQuery, PrivateDocument>
{
    public Task<PrivateDocument> Handle(DownloadImportTemplateQuery request, CancellationToken ct) =>
        Task.FromResult(service.GetTemplate(request.Kind, request.Format));
}
