using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Queries.Handlers;

public sealed class GetInvoiceByIdHandler(IInvoiceService service) : IRequestHandler<GetInvoiceByIdQuery, InvoiceResponse>
{
    public Task<InvoiceResponse> Handle(GetInvoiceByIdQuery request, CancellationToken ct) => service.GetAsync(request.Id, request.Actor, ct);
}
