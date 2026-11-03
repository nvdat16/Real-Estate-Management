using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries;

public sealed record SearchKycQuery(SearchWorkflowRequest Request, WorkflowActor Actor) : IRequest<PagedResult<KycResponse>>;
