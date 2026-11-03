using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;


namespace Bds.Service.RealEstate.Interfaces;

public interface ICommissionService
{
    Task<CommissionResponse> ApproveCommissionAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct);
    Task<CommissionResponse> PayCommissionAsync(Guid id, WorkflowPaymentRequest request, WorkflowActor actor, CancellationToken ct);
    Task<CommissionResponse> CancelCommissionAsync(Guid id, WorkflowReasonRequest request, WorkflowActor actor, CancellationToken ct);
    Task<CommissionResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<PagedResult<CommissionResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct);
}
