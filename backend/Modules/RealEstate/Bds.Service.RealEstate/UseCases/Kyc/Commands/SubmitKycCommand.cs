using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands;

public sealed record SubmitKycCommand(string IdentityNumber, Stream Document, long Length, string ContentType, WorkflowActor Actor) : IRequest<KycResponse>;
