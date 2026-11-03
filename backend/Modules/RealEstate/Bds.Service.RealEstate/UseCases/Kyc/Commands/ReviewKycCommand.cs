using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands;

public sealed record ReviewKycCommand(Guid Id, ReviewKycRequest Request, WorkflowActor Actor) : IRequest<KycResponse>;
