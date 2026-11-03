using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Queries.Handlers;

public sealed class SearchContractsHandler(IContractService service) : IRequestHandler<SearchContractsQuery, PagedResult<ContractResponse>>
{
    public Task<PagedResult<ContractResponse>> Handle(SearchContractsQuery request, CancellationToken ct) => service.SearchAsync(request.Request, request.Actor, ct);
}
