using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class CreateContractHandler(IContractService service) : IRequestHandler<CreateContractCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(CreateContractCommand request, CancellationToken ct) => service.CreateContractAsync(request.Request, request.Actor, ct);
}
