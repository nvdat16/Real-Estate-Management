using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries;

public sealed record GetExportByIdQuery(Guid Id, WorkflowActor Actor) : IRequest<ExportJobResponse>;
