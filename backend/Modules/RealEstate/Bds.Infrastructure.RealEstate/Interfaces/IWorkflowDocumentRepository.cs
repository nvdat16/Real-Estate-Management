using Bds.Infrastructure.RealEstate.ReadModels;

namespace Bds.Infrastructure.RealEstate.Interfaces;

public interface IWorkflowDocumentRepository
{
    Task<WorkflowDocument?> GetAsync(string kind, Guid id, Guid actor, bool isAdmin, CancellationToken ct);
    Task<bool> AttachAsync(string kind, Guid id, string key, string hash, CancellationToken ct);
    Task<IReadOnlyList<WorkflowJobReadModel>> PendingAsync(CancellationToken ct);
    Task<WorkflowJobReadModel?> GetJobAsync(Guid id, CancellationToken ct);
    Task<bool> ClaimAsync(Guid id, CancellationToken ct);
    Task CompleteAsync(Guid id, bool success, CancellationToken ct);
    Task<string?> AgentKycStatusAsync(Guid customerId, Guid actor, CancellationToken ct);
}
