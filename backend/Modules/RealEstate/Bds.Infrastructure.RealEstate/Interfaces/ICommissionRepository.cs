using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.BuildingBlocks.Application.Models;

namespace Bds.Infrastructure.RealEstate.Interfaces;

public interface ICommissionRepository
{
    Task<CommissionReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct);
    Task<(IReadOnlyList<CommissionReadModel> Items, int Total)> SearchAsync(Guid actor, bool isAdmin, string? status, string? keyword, PageOptions paging, CancellationToken ct);
    Task<WorkflowWriteResult> WriteAsync(string action, Guid id, Guid actor, bool isAdmin, string payload, CancellationToken ct);
}
