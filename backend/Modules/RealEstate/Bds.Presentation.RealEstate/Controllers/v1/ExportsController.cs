using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Exports.Commands;
using Bds.Service.RealEstate.UseCases.Exports.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/exports")]
[Authorize(Policy = Permissions.ReportsRead)]
public sealed class ExportsController(IMediator mediator) : ControllerBase
{
    private WorkflowActor Actor() => new(User.GetUserId(), User.GetEmail(), User.IsInRole("Admin"));

    [HttpPost]
    public async Task<ActionResult<ExportJobResponse>> Create(CreateExportRequest request, CancellationToken ct)
    {
        var job = await mediator.Send(new CreateExportCommand(request, Actor()), ct);
        return AcceptedAtAction(nameof(Get), new { id = job.Id }, job);
    }

    [HttpGet]
    public Task<PagedResult<ExportJobResponse>> Search([FromQuery] SearchExportsRequest request, CancellationToken ct) =>
        mediator.Send(new SearchExportsQuery(request, Actor()), ct);

    [HttpGet("{id:guid}")]
    public Task<ExportJobResponse> Get(Guid id, CancellationToken ct) =>
        mediator.Send(new GetExportByIdQuery(id, Actor()), ct);

    [HttpGet("{id:guid}/file")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var document = await mediator.Send(new DownloadExportQuery(id, Actor()), ct);
        Response.Headers.CacheControl = "no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(document.Content, document.ContentType, document.FileName);
    }
}
