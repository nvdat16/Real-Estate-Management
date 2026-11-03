using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Contracts.Commands;

public sealed record SignContractCommand(Guid Id, SignContractRequest Request, WorkflowActor Actor) : IRequest<ContractResponse>;
