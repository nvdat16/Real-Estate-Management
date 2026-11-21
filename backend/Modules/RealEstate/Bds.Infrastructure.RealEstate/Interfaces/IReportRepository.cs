using Bds.Infrastructure.RealEstate.ReadModels;

namespace Bds.Infrastructure.RealEstate.Interfaces;

public interface IReportRepository
{
    Task<IReadOnlyList<StatusCountReadModel>> CountListingsAsync(ReportFilter filter, CancellationToken ct);
    Task<IReadOnlyList<StatusCountReadModel>> CountContractsAsync(ReportFilter filter, CancellationToken ct);
    Task<IReadOnlyList<StatusCountReadModel>> CountSignedContractsAsync(ReportFilter filter, CancellationToken ct);
    Task<IReadOnlyList<StatusCountReadModel>> CountCommissionsAsync(ReportFilter filter, CancellationToken ct);
    Task<IReadOnlyList<PeriodCountReadModel>> CountByPeriodAsync(string kind, string unit, ReportFilter filter, CancellationToken ct);
    Task<IReadOnlyList<ProjectInventoryReadModel>> GetInventoryAsync(Guid actor, bool isAdmin, CancellationToken ct);
}
