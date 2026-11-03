using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Commands.Handlers;

public sealed class CancelCommissionHandler(ICommissionService service) : IRequestHandler<CancelCommissionCommand, CommissionResponse>
{
    public Task<CommissionResponse> Handle(CancelCommissionCommand request, CancellationToken ct) => service.CancelCommissionAsync(request.Id, request.Request, request.Actor, ct);
}
