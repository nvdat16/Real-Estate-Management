using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries.Handlers;

public sealed class GetKycByIdHandler(IKycService service) : IRequestHandler<GetKycByIdQuery, KycResponse>
{
    public Task<KycResponse> Handle(GetKycByIdQuery request, CancellationToken ct) => service.GetAsync(request.Id, request.Actor, ct);
}
