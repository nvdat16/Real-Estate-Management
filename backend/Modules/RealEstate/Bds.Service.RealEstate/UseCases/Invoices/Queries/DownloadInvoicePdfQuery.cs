using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Invoices.Queries;

public sealed record DownloadInvoicePdfQuery(Guid Id, WorkflowActor Actor) : IRequest<PrivateDocument>;
