using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Kyc.Commands;
using Bds.Service.RealEstate.UseCases.Kyc.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/kyc")]
[Authorize]
public sealed class KycController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpGet]
    public Task<PagedResult<KycResponse>> Search([FromQuery] SearchWorkflowRequest request, CancellationToken ct) =>
        mediator.Send(new SearchKycQuery(request, Actor()), ct);

    [HttpGet("{id:guid}")]
    public Task<KycResponse> Get(Guid id, CancellationToken ct) =>
        mediator.Send(new GetKycByIdQuery(id, Actor()), ct);
    [HttpGet("{id:guid}/document")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var document = await mediator.Send(new DownloadKycDocumentQuery(id, Actor()), ct);
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(document.Content, document.ContentType, document.FileName);
    }
    [HttpPost("{id:guid}/review")]
    [Authorize(Policy = Permissions.KycReview)]
    public Task<KycResponse> ReviewKyc(Guid id, ReviewKycRequest request, CancellationToken ct) =>
        mediator.Send(new ReviewKycCommand(id, request, Actor()), ct);
    [HttpPost]
    [Authorize(Policy = Permissions.KycSubmit)]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<KycResponse> Submit([FromForm] string identityNumber, IFormFile document, CancellationToken ct)
    {
        await using var stream = document.OpenReadStream();
        return await mediator.Send(new SubmitKycCommand(identityNumber, stream, document.Length, document.ContentType, Actor()), ct);
    }

    [HttpPost("callback")]
    [AllowAnonymous]
    public async Task<IActionResult> Callback(KycCallbackRequest request, [FromHeader(Name = "X-Kyc-Signature")] string signature, CancellationToken ct)
    {
        await mediator.Send(new ProcessKycCallbackCommand(request, signature), ct);
        return NoContent();
    }

    [HttpGet("customers/{customerId:guid}/status")]
    [Authorize(Policy = Permissions.ContractsCreate)]
    public async Task<IActionResult> AgentStatus(Guid customerId, CancellationToken ct) =>
        Ok(new { Status = await mediator.Send(new GetCustomerKycStatusQuery(customerId, Actor()), ct), Provider = "Chế độ demo" });
}
