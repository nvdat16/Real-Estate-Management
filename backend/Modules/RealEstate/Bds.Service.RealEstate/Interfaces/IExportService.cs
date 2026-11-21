using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.Interfaces;

public interface IExportService
{
    Task<ExportJobResponse> CreateAsync(CreateExportRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ExportJobResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<PagedResult<ExportJobResponse>> SearchAsync(SearchExportsRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task GenerateAsync(Guid id, CancellationToken ct);
}
