using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;

namespace Bds.Infrastructure.RealEstate.Interfaces;

public interface IExportRepository
{
    Task<ExportWriteResult> CreateAsync(Guid id, Guid actor, bool isAdmin, string type, string format, string filters, CancellationToken ct);
    Task<ExportJobReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct);
    Task<(IReadOnlyList<ExportJobReadModel> Items, int Total)> SearchAsync(Guid actor, string? type, PageOptions paging, CancellationToken ct);
    Task<bool> CompleteAsync(Guid id, string key, string hash, string fileName, int rows, bool truncated, CancellationToken ct);
    Task<IReadOnlyList<ExportListingReadModel>> GetListingsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct);
    Task<IReadOnlyList<ExportContractReadModel>> GetContractsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct);
    Task<IReadOnlyList<ExportCommissionReadModel>> GetCommissionsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct);
}
