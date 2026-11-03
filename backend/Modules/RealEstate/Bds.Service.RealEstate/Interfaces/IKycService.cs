using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Kyc.Commands;

namespace Bds.Service.RealEstate.Interfaces;

public interface IKycService
{
    Task<KycResponse> ReviewKycAsync(Guid id, ReviewKycRequest request, WorkflowActor actor, CancellationToken ct);
    Task<KycResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<PagedResult<KycResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<KycResponse> SubmitAsync(SubmitKycCommand command, CancellationToken ct);
    Task ProcessCallbackAsync(KycCallbackRequest request, string signature, CancellationToken ct);
    Task<string> AgentStatusAsync(Guid customerId, WorkflowActor actor, CancellationToken ct);
}
