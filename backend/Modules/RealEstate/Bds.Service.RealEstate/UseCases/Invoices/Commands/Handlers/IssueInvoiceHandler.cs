using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands.Handlers;

public sealed class IssueInvoiceHandler(IInvoiceService service) : IRequestHandler<IssueInvoiceCommand, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(IssueInvoiceCommand request, CancellationToken ct) => service.IssueInvoiceAsync(request.Id, request.Request, request.Actor, ct);
}
