using Bds.Model.Dto.RealEstate.Requests;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Kyc.Commands;

public sealed record ProcessKycCallbackCommand(KycCallbackRequest Request, string Signature) : IRequest;
