using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class UpdateContractHandler(IContractService service) : IRequestHandler<UpdateContractCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(UpdateContractCommand request, CancellationToken ct) => service.UpdateContractAsync(request.Id, request.Request, request.Actor, ct);
}
