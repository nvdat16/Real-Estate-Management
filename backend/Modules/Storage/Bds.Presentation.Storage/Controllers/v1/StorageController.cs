using Bds.BuildingBlocks.Application.Security;
using Bds.Model.Dto.Storage.Responses;
using Bds.Service.Storage.UseCases.Images.Queries;
using Bds.Service.Storage.UseCases.Images.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bds.Presentation.Storage.Controllers.v1;

[ApiController]
[Route("api/v1/storage")]
public sealed class StorageController(IMediator mediator) : ControllerBase
{
    [HttpPost("images")]
    [Authorize(Policy = Permissions.ListingsCreate)]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<ActionResult<UploadImageResponse>> UploadImage(IFormFile file, CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();
        var response = await mediator.Send(new UploadImageCommand(content, file.Length, file.ContentType), cancellationToken);
        response = response with { Url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{response.Url}" };
        return Created(response.Url, response);
    }

    [HttpGet("images/{key}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetImage(string key, CancellationToken cancellationToken)
    {
        var (content, contentType) = await mediator.Send(new GetImageQuery(key), cancellationToken);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(content, contentType);
    }
}
