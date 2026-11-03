using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class SignContractHandler(IContractService service) : IRequestHandler<SignContractCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(SignContractCommand request, CancellationToken ct) => service.SignContractAsync(request.Id, request.Request, request.Actor, ct);
}
