using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Imports.Commands;

namespace Bds.Service.RealEstate.Interfaces;

public interface IImportService
{
    Task<ImportResultResponse> ImportProjectsAsync(ImportProjectsCommand command, CancellationToken ct);
    Task<ImportResultResponse> ImportPropertiesAsync(ImportPropertiesCommand command, CancellationToken ct);
    PrivateDocument GetTemplate(string kind, string format);
}
