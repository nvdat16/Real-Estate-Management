using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands.Handlers;

public sealed class RecordInvoicePaymentHandler(IInvoiceService service) : IRequestHandler<RecordInvoicePaymentCommand, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(RecordInvoicePaymentCommand request, CancellationToken ct) => service.RecordInvoicePaymentAsync(request.Id, request.Request, request.Actor, ct);
}
