using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.Interfaces;

public interface IReportService
{
    Task<DashboardResponse> GetDashboardAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PeriodReportResponse> GetListingReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PeriodReportResponse> GetContractReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct);
}
