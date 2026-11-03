using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Commissions.Commands;

public sealed record ApproveCommissionCommand(Guid Id, VersionRequest Request, WorkflowActor Actor) : IRequest<CommissionResponse>;
