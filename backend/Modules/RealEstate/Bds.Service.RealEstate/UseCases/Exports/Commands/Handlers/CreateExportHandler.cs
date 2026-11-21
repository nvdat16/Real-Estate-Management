using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Commands.Handlers;

public sealed class CreateExportHandler(IExportService service) : IRequestHandler<CreateExportCommand, ExportJobResponse>
{
    public Task<ExportJobResponse> Handle(CreateExportCommand request, CancellationToken ct) => service.CreateAsync(request.Request, request.Actor, ct);
}
