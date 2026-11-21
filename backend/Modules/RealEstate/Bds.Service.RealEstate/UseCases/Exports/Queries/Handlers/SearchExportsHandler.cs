using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries.Handlers;

public sealed class SearchExportsHandler(IExportService service) : IRequestHandler<SearchExportsQuery, PagedResult<ExportJobResponse>>
{
    public Task<PagedResult<ExportJobResponse>> Handle(SearchExportsQuery request, CancellationToken ct) => service.SearchAsync(request.Request, request.Actor, ct);
}
