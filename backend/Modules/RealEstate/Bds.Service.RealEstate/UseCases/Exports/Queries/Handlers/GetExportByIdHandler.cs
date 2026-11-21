using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries.Handlers;

public sealed class GetExportByIdHandler(IExportService service) : IRequestHandler<GetExportByIdQuery, ExportJobResponse>
{
    public Task<ExportJobResponse> Handle(GetExportByIdQuery request, CancellationToken ct) => service.GetAsync(request.Id, request.Actor, ct);
}
