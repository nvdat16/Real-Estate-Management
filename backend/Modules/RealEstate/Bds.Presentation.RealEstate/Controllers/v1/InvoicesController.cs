using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Invoices.Commands;
using Bds.Service.RealEstate.UseCases.Invoices.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/invoices")]
[Authorize]
public sealed class InvoicesController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpGet]
    public Task<PagedResult<InvoiceResponse>> Search([FromQuery] SearchWorkflowRequest request, CancellationToken ct) =>
        mediator.Send(new SearchInvoicesQuery(request, Actor()), ct);

    [HttpGet("{id:guid}")]
    public Task<InvoiceResponse> Get(Guid id, CancellationToken ct) =>
        mediator.Send(new GetInvoiceByIdQuery(id, Actor()), ct);
    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var document = await mediator.Send(new DownloadInvoicePdfQuery(id, Actor()), ct);
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(document.Content, document.ContentType, document.FileName);
    }
    [HttpPost("")]
    [Authorize(Policy = Permissions.InvoicesManage)]
    public Task<InvoiceResponse> CreateInvoice(CreateInvoiceRequest request, CancellationToken ct) =>
        mediator.Send(new CreateInvoiceCommand(request, Actor()), ct);
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.InvoicesManage)]
    public Task<InvoiceResponse> UpdateInvoice(Guid id, UpdateInvoiceRequest request, CancellationToken ct) =>
        mediator.Send(new UpdateInvoiceCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/issue")]
    [Authorize(Policy = Permissions.InvoicesManage)]
    public Task<InvoiceResponse> IssueInvoice(Guid id, VersionRequest request, CancellationToken ct) =>
        mediator.Send(new IssueInvoiceCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/pay")]
    [Authorize(Policy = Permissions.InvoicesManage)]
    public Task<InvoiceResponse> RecordInvoicePayment(Guid id, WorkflowPaymentRequest request, CancellationToken ct) =>
        mediator.Send(new RecordInvoicePaymentCommand(id, request, Actor()), ct);
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = Permissions.InvoicesManage)]
    public Task<InvoiceResponse> CancelInvoice(Guid id, WorkflowReasonRequest request, CancellationToken ct) =>
        mediator.Send(new CancelInvoiceCommand(id, request, Actor()), ct);
}
