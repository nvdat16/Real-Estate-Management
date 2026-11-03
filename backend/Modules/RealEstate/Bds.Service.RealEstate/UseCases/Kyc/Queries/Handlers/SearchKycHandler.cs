using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries.Handlers;

public sealed class SearchKycHandler(IKycService service) : IRequestHandler<SearchKycQuery, PagedResult<KycResponse>>
{
    public Task<PagedResult<KycResponse>> Handle(SearchKycQuery request, CancellationToken ct) => service.SearchAsync(request.Request, request.Actor, ct);
}
