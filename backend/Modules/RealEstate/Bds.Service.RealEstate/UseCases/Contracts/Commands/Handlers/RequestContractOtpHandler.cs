using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands.Handlers;

public sealed class RequestContractOtpHandler(IContractService service) : IRequestHandler<RequestContractOtpCommand, ContractResponse>
{
    public Task<ContractResponse> Handle(RequestContractOtpCommand request, CancellationToken ct) => service.RequestContractOtpAsync(request.Id, request.Request, request.Actor, ct);
}
