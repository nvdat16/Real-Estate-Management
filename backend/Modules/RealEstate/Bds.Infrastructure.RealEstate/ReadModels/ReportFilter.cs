namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed record ReportFilter(Guid Actor, bool IsAdmin, DateTime From, DateTime To);
