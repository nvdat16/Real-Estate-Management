using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;


namespace Bds.Service.RealEstate.Interfaces;

public interface IContractService
{
    Task<ContractResponse> CreateContractAsync(CreateContractRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> UpdateContractAsync(Guid id, UpdateContractRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> SendContractForSigningAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> RequestContractOtpAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> SignContractAsync(Guid id, SignContractRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> CancelContractAsync(Guid id, WorkflowReasonRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<PagedResult<ContractResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct);
    Task<ContractResponse> ReleaseRentedPropertyAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct);
}
