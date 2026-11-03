using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries.Handlers;

public sealed class GetCustomerKycStatusHandler(IKycService service) : IRequestHandler<GetCustomerKycStatusQuery, string>
{
    public Task<string> Handle(GetCustomerKycStatusQuery request, CancellationToken ct) => service.AgentStatusAsync(request.CustomerId, request.Actor, ct);
}
