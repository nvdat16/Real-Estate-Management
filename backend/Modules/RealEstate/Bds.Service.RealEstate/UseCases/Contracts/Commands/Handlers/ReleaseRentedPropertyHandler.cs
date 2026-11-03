using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class ReleaseRentedPropertyHandler(IContractService service) : IRequestHandler<ReleaseRentedPropertyCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(ReleaseRentedPropertyCommand request, CancellationToken ct) => service.ReleaseRentedPropertyAsync(request.Id, request.Request, request.Actor, ct);
}
