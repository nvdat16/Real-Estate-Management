using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Commands;

public sealed record IssueInvoiceCommand(Guid Id, VersionRequest Request, WorkflowActor Actor) : IRequest<InvoiceResponse>;
