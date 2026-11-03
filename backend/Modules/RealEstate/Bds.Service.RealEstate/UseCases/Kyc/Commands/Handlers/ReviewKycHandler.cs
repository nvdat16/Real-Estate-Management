using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands.Handlers;

public sealed class ReviewKycHandler(IKycService service) : IRequestHandler<ReviewKycCommand, KycResponse>
{
    public Task<KycResponse> Handle(ReviewKycCommand request, CancellationToken ct) => service.ReviewKycAsync(request.Id, request.Request, request.Actor, ct);
}
