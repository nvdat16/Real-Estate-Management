using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands.Handlers;

public sealed class SubmitKycHandler(IKycService service) : IRequestHandler<SubmitKycCommand, KycResponse>
{
    public Task<KycResponse> Handle(SubmitKycCommand request, CancellationToken ct) => service.SubmitAsync(request, ct);
}
