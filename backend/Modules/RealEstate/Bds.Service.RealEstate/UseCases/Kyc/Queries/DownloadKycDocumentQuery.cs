using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries;

public sealed record DownloadKycDocumentQuery(Guid Id, WorkflowActor Actor) : IRequest<PrivateDocument>;
