using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Queries.Handlers;

public sealed class GetContractByIdHandler(IContractService service) : IRequestHandler<GetContractByIdQuery, ContractResponse>
{
    public Task<ContractResponse> Handle(GetContractByIdQuery request, CancellationToken ct) => service.GetAsync(request.Id, request.Actor, ct);
}
