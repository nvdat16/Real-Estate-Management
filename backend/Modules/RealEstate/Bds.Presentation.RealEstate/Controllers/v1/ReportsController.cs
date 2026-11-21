using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Reports.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/reports")]
[Authorize(Policy = Permissions.ReportsRead)]
public sealed class ReportsController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpGet("dashboard")]
    public Task<DashboardResponse> Dashboard([FromQuery] ReportRequest request, CancellationToken ct) =>
        mediator.Send(new GetDashboardQuery(request, Actor()), ct);

    [HttpGet("listings")]
    public Task<PeriodReportResponse> Listings([FromQuery] ReportRequest request, CancellationToken ct) =>
        mediator.Send(new GetListingReportQuery(request, Actor()), ct);

    [HttpGet("contracts")]
    public Task<PeriodReportResponse> Contracts([FromQuery] ReportRequest request, CancellationToken ct) =>
        mediator.Send(new GetContractReportQuery(request, Actor()), ct);
}
