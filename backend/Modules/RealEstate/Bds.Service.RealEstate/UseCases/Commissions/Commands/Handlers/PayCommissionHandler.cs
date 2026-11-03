using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Commands.Handlers;

public sealed class PayCommissionHandler(ICommissionService service) : IRequestHandler<PayCommissionCommand, CommissionResponse>
{
    public Task<CommissionResponse> Handle(PayCommissionCommand request, CancellationToken ct) => service.PayCommissionAsync(request.Id, request.Request, request.Actor, ct);
}
