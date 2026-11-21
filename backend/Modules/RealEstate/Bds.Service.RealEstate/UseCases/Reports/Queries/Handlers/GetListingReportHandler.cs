using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Reports.Queries.Handlers;

public sealed class GetListingReportHandler(IReportService service) : IRequestHandler<GetListingReportQuery, PeriodReportResponse>
{
    public Task<PeriodReportResponse> Handle(GetListingReportQuery request, CancellationToken ct) => service.GetListingReportAsync(request.Request, request.Actor, ct);
}
