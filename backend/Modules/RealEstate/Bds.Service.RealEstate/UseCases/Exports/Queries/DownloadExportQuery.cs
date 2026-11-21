using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries;

public sealed record DownloadExportQuery(Guid Id, WorkflowActor Actor) : IRequest<PrivateDocument>;
