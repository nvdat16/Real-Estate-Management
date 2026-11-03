using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Queries;

public sealed record SearchCommissionsQuery(SearchWorkflowRequest Request, WorkflowActor Actor) : IRequest<PagedResult<CommissionResponse>>;
