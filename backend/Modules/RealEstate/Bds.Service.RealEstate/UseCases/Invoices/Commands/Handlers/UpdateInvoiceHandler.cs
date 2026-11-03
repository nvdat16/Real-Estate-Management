using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands.Handlers;

public sealed class UpdateInvoiceHandler(IInvoiceService service) : IRequestHandler<UpdateInvoiceCommand, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(UpdateInvoiceCommand request, CancellationToken ct) => service.UpdateInvoiceAsync(request.Id, request.Request, request.Actor, ct);
}
