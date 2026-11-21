using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Reports.Queries.Handlers;

public sealed class GetDashboardHandler(IReportService service) : IRequestHandler<GetDashboardQuery, DashboardResponse>
{
    public Task<DashboardResponse> Handle(GetDashboardQuery request, CancellationToken ct) => service.GetDashboardAsync(request.Request, request.Actor, ct);
}
