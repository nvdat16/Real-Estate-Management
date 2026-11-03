using Bds.BuildingBlocks.Application.Models;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Queries.Handlers;

public sealed class DownloadInvoicePdfHandler(IInvoiceService service) : IRequestHandler<DownloadInvoicePdfQuery, PrivateDocument>
{
    public Task<PrivateDocument> Handle(DownloadInvoicePdfQuery request, CancellationToken ct) => service.DownloadAsync(request.Id, request.Actor, ct);
}
