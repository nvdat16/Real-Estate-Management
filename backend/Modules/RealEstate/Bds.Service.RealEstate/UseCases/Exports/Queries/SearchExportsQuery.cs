using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Exports.Queries;

public sealed record SearchExportsQuery(SearchExportsRequest Request, WorkflowActor Actor) : IRequest<PagedResult<ExportJobResponse>>;
