using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands.Handlers;

public sealed class ProcessKycCallbackHandler(IKycService service) : IRequestHandler<ProcessKycCallbackCommand>
{
    public Task Handle(ProcessKycCallbackCommand request, CancellationToken ct) => service.ProcessCallbackAsync(request.Request, request.Signature, ct);
}
