using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Contracts.Commands;
using Bds.Service.RealEstate.UseCases.Contracts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/contracts")]
[Authorize]
public sealed class ContractsController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpGet]
    public Task<PagedResult<ContractResponse>> Search([FromQuery] SearchWorkflowRequest request, CancellationToken ct) =>
        mediator.Send(new SearchContractsQuery(request, Actor()), ct);

    [HttpGet("{id:guid}")]
    public Task<ContractResponse> Get(Guid id, CancellationToken ct) =>
        mediator.Send(new GetContractByIdQuery(id, Actor()), ct);
    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var document = await mediator.Send(new DownloadContractPdfQuery(id, Actor()), ct);
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(document.Content, document.ContentType, document.FileName);
    }
    [HttpPost("")]
    [Authorize(Policy = Permissions.ContractsCreate)]
    public Task<ContractResponse> CreateContract(CreateContractRequest request, CancellationToken ct) =>
        mediator.Send(new CreateContractCommand(request, Actor()), ct);
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.ContractsCreate)]
    public Task<ContractResponse> UpdateContract(Guid id, UpdateContractRequest request, CancellationToken ct) =>
        mediator.Send(new UpdateContractCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/send")]
    [Authorize(Policy = Permissions.ContractsCreate)]
    public Task<ContractResponse> SendContractForSigning(Guid id, VersionRequest request, CancellationToken ct) =>
        mediator.Send(new SendContractForSigningCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/otp")]
    [Authorize(Policy = Permissions.ContractsSign)]
    public Task<ContractResponse> RequestContractOtp(Guid id, VersionRequest request, CancellationToken ct) =>
        mediator.Send(new RequestContractOtpCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/sign")]
    [Authorize(Policy = Permissions.ContractsSign)]
    public Task<ContractResponse> SignContract(Guid id, SignContractRequest request, CancellationToken ct) =>
        mediator.Send(new SignContractCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/release-rental")]
    [Authorize(Roles = "Admin")]
    public Task<ContractResponse> ReleaseRental(Guid id, VersionRequest request, CancellationToken ct) =>
        mediator.Send(new ReleaseRentedPropertyCommand(id, request, Actor()), ct);

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = Permissions.ContractsCreate)]
    public Task<ContractResponse> CancelContract(Guid id, WorkflowReasonRequest request, CancellationToken ct) =>
        mediator.Send(new CancelContractCommand(id, request, Actor()), ct);
}
