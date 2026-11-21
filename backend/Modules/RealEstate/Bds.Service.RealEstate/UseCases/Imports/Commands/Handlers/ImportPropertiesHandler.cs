using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Imports.Commands.Handlers;

public sealed class ImportPropertiesHandler(IImportService service) : IRequestHandler<ImportPropertiesCommand, ImportResultResponse>
{
    public Task<ImportResultResponse> Handle(ImportPropertiesCommand request, CancellationToken ct) => service.ImportPropertiesAsync(request, ct);
}
