using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Commands.Handlers;

public sealed class ApproveCommissionHandler(ICommissionService service) : IRequestHandler<ApproveCommissionCommand, CommissionResponse>
{
    public Task<CommissionResponse> Handle(ApproveCommissionCommand request, CancellationToken ct) => service.ApproveCommissionAsync(request.Id, request.Request, request.Actor, ct);
}
