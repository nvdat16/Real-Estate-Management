using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Imports.Commands.Handlers;

public sealed class ImportProjectsHandler(IImportService service) : IRequestHandler<ImportProjectsCommand, ImportResultResponse>
{
    public Task<ImportResultResponse> Handle(ImportProjectsCommand request, CancellationToken ct) => service.ImportProjectsAsync(request, ct);
}
