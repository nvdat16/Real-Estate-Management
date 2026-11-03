using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class CancelContractHandler(IContractService service) : IRequestHandler<CancelContractCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(CancelContractCommand request, CancellationToken ct) => service.CancelContractAsync(request.Id, request.Request, request.Actor, ct);
}
