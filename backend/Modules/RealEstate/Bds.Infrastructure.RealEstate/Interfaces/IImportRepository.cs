using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;

namespace Bds.Infrastructure.RealEstate.Interfaces;

public interface IImportRepository
{
    Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportProjectsAsync(IReadOnlyList<ProjectImportItem> items, CancellationToken ct);
    Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportPropertiesAsync(IReadOnlyList<PropertyImportItem> items, CancellationToken ct);
}
