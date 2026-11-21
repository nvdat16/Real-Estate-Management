using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Reports.Queries.Handlers;

public sealed class GetContractReportHandler(IReportService service) : IRequestHandler<GetContractReportQuery, PeriodReportResponse>
{
    public Task<PeriodReportResponse> Handle(GetContractReportQuery request, CancellationToken ct) => service.GetContractReportAsync(request.Request, request.Actor, ct);
}
