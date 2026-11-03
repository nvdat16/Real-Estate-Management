using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Queries.Handlers;

public sealed class SearchInvoicesHandler(IInvoiceService service) : IRequestHandler<SearchInvoicesQuery, PagedResult<InvoiceResponse>>
{
    public Task<PagedResult<InvoiceResponse>> Handle(SearchInvoicesQuery request, CancellationToken ct) => service.SearchAsync(request.Request, request.Actor, ct);
}
