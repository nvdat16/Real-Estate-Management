using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Queries;

public sealed record SearchContractsQuery(SearchWorkflowRequest Request, WorkflowActor Actor) : IRequest<PagedResult<ContractResponse>>;
