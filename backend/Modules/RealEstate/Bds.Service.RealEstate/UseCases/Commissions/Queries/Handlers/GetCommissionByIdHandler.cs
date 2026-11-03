using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Queries.Handlers;

public sealed class GetCommissionByIdHandler(ICommissionService service) : IRequestHandler<GetCommissionByIdQuery, CommissionResponse>
{
    public Task<CommissionResponse> Handle(GetCommissionByIdQuery request, CancellationToken ct) => service.GetAsync(request.Id, request.Actor, ct);
}
