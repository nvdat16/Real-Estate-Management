using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class SendContractForSigningHandler(IContractService service) : IRequestHandler<SendContractForSigningCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(SendContractForSigningCommand request, CancellationToken ct) => service.SendContractForSigningAsync(request.Id, request.Request, request.Actor, ct);
}
