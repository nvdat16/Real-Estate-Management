using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands.Handlers;

public sealed class CancelInvoiceHandler(IInvoiceService service) : IRequestHandler<CancelInvoiceCommand, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(CancelInvoiceCommand request, CancellationToken ct) => service.CancelInvoiceAsync(request.Id, request.Request, request.Actor, ct);
}
