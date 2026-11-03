using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries;

public sealed record GetKycByIdQuery(Guid Id, WorkflowActor Actor) : IRequest<KycResponse>;
