using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Commissions.Commands;
using Bds.Service.RealEstate.UseCases.Commissions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/commissions")]
[Authorize]
public sealed class CommissionsController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpGet]
    public Task<PagedResult<CommissionResponse>> Search([FromQuery] SearchWorkflowRequest request, CancellationToken ct) =>
        mediator.Send(new SearchCommissionsQuery(request, Actor()), ct);

    [HttpGet("{id:guid}")]
    public Task<CommissionResponse> Get(Guid id, CancellationToken ct) =>
        mediator.Send(new GetCommissionByIdQuery(id, Actor()), ct);
    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = Permissions.CommissionsManage)]
    public Task<CommissionResponse> ApproveCommission(Guid id, VersionRequest request, CancellationToken ct) =>
        mediator.Send(new ApproveCommissionCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/pay")]
    [Authorize(Policy = Permissions.CommissionsManage)]
    public Task<CommissionResponse> PayCommission(Guid id, WorkflowPaymentRequest request, CancellationToken ct) =>
        mediator.Send(new PayCommissionCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = Permissions.CommissionsManage)]
    public Task<CommissionResponse> CancelCommission(Guid id, WorkflowReasonRequest request, CancellationToken ct) =>
        mediator.Send(new CancelCommissionCommand(id, request, Actor()), ct);
}
