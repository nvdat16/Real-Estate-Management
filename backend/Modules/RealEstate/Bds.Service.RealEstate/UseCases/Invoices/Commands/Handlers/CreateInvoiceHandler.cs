using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands.Handlers;

public sealed class CreateInvoiceHandler(IInvoiceService service) : IRequestHandler<CreateInvoiceCommand, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(CreateInvoiceCommand request, CancellationToken ct) => service.CreateInvoiceAsync(request.Request, request.Actor, ct);
}
