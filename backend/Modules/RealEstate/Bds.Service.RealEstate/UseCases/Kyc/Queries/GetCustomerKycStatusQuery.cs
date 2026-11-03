using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Queries;

public sealed record GetCustomerKycStatusQuery(Guid CustomerId, WorkflowActor Actor) : IRequest<string>;
