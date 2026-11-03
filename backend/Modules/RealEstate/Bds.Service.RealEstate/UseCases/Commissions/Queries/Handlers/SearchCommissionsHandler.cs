using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Queries.Handlers;

public sealed class SearchCommissionsHandler(ICommissionService service) : IRequestHandler<SearchCommissionsQuery, PagedResult<CommissionResponse>>
{
    public Task<PagedResult<CommissionResponse>> Handle(SearchCommissionsQuery request, CancellationToken ct) => service.SearchAsync(request.Request, request.Actor, ct);
}
