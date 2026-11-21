using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.UseCases.Reports;

public static class ReportMapping
{
    public static DashboardResponse ToDashboard(DateOnly from, DateOnly to,
        IReadOnlyList<StatusCountReadModel> listings, IReadOnlyList<StatusCountReadModel> contracts,
        IReadOnlyList<StatusCountReadModel> signed, IReadOnlyList<StatusCountReadModel> commissions,
        IReadOnlyList<ProjectInventoryReadModel> inventory) => new()
    {
        From = from,
        To = to,
        TotalListings = listings.Sum(x => x.Total),
        ListingsByStatus = Group(listings, x => x.Status, ReportRules.ListingStatuses),
        TotalContracts = contracts.Sum(x => x.Total),
        ContractsByStatus = Group(contracts, x => x.Status, ReportRules.ContractStatuses),
        SignedContracts = signed.Sum(x => x.Total),
        SignedValue = signed.Sum(x => x.Amount),
        CommissionsByStatus = Group(commissions, x => x.Status, ReportRules.CommissionStatuses),
        Inventory = inventory.Select(ToResponse).ToList(),
        GeneratedAt = DateTime.UtcNow,
    };

    public static PeriodReportResponse ToPeriodReport(DateOnly from, DateOnly to, string groupBy,
        IReadOnlyList<StatusCountReadModel> counts, IReadOnlyList<PeriodCountReadModel> timeline, IEnumerable<string> statuses) => new()
    {
        From = from,
        To = to,
        GroupBy = groupBy,
        Total = counts.Sum(x => x.Total),
        ByStatus = Group(counts, x => x.Status, statuses),
        ByType = Group(counts, x => x.Type ?? "", ReportRules.ListingTypes),
        Timeline = timeline.Select(x => new PeriodCountResponse
        {
            Period = DateOnly.FromDateTime(x.Period),
            Status = x.Status,
            Count = x.Total,
        }).ToList(),
        GeneratedAt = DateTime.UtcNow,
    };

    public static ProjectInventoryResponse ToResponse(ProjectInventoryReadModel row) => new()
    {
        ProjectId = row.ProjectId,
        Code = row.Code,
        Name = row.Name,
        Total = row.Total,
        Available = row.Available,
        Reserved = row.Reserved,
        Sold = row.Sold,
        Rented = row.Rented,
    };

    // Known keys are always listed, with zero counts, so charts keep a stable shape.
    private static List<StatusCountResponse> Group(IEnumerable<StatusCountReadModel> rows, Func<StatusCountReadModel, string> key, IEnumerable<string> known)
    {
        var totals = rows.GroupBy(key).ToDictionary(g => g.Key, g => (Count: g.Sum(x => x.Total), Amount: g.Sum(x => x.Amount)));
        var keys = known.ToList();
        return keys.Concat(totals.Keys.Except(keys)).Select(k => new StatusCountResponse
        {
            Status = k,
            Count = totals.GetValueOrDefault(k).Count,
            Amount = totals.GetValueOrDefault(k).Amount,
        }).ToList();
    }
}
