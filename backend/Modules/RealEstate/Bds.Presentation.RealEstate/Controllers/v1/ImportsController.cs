using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Imports.Commands;
using Bds.Service.RealEstate.UseCases.Imports.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bds.Presentation.RealEstate.Controllers.v1;

[ApiController]
[Route("api/v1/imports")]
[Authorize(Policy = Permissions.ProjectsManage)]
public sealed class ImportsController(IMediator mediator) : ControllerBase
{
    private const int MaxRequestBytes = 6 * 1024 * 1024;

    [HttpGet("templates/{kind}")]
    public async Task<IActionResult> Template(string kind, [FromQuery] string format = "xlsx", CancellationToken ct = default)
    {
        var document = await mediator.Send(new DownloadImportTemplateQuery(kind, format), ct);
        return File(document.Content, document.ContentType, document.FileName);
    }

    [HttpPost("projects")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    public async Task<ActionResult<ImportResultResponse>> Projects(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return ToResult(await mediator.Send(new ImportProjectsCommand(stream, file.FileName, file.Length), ct));
    }

    [HttpPost("properties")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    public async Task<ActionResult<ImportResultResponse>> Properties(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return ToResult(await mediator.Send(new ImportPropertiesCommand(stream, file.FileName, file.Length), ct));
    }

    // Rows are imported all-or-nothing; any row error rejects the whole file with the full error list.
    private ActionResult<ImportResultResponse> ToResult(ImportResultResponse result) =>
        result.Errors.Count > 0 ? UnprocessableEntity(result) : Ok(result);
}
