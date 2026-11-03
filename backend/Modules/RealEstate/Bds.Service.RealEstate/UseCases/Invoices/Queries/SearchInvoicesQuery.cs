using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Queries;

public sealed record SearchInvoicesQuery(SearchWorkflowRequest Request, WorkflowActor Actor) : IRequest<PagedResult<InvoiceResponse>>;
