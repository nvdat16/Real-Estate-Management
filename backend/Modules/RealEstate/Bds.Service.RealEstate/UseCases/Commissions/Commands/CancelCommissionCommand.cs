using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Commands;

public sealed record CancelCommissionCommand(Guid Id, WorkflowReasonRequest Request, WorkflowActor Actor) : IRequest<CommissionResponse>;
