using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Queries;

public sealed record DownloadContractPdfQuery(Guid Id, WorkflowActor Actor) : IRequest<PrivateDocument>;
