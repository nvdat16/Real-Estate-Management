using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Commands;

public sealed record CreateExportCommand(CreateExportRequest Request, WorkflowActor Actor) : IRequest<ExportJobResponse>;
