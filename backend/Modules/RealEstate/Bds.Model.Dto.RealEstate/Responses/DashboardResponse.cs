namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class DashboardResponse
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public long TotalListings { get; init; }
    public IReadOnlyList<StatusCountResponse> ListingsByStatus { get; init; } = [];
    public long TotalContracts { get; init; }
    public IReadOnlyList<StatusCountResponse> ContractsByStatus { get; init; } = [];
    public long SignedContracts { get; init; }
    public decimal SignedValue { get; init; }
    public IReadOnlyList<StatusCountResponse> CommissionsByStatus { get; init; } = [];
    public IReadOnlyList<ProjectInventoryResponse> Inventory { get; init; } = [];
    public DateTime GeneratedAt { get; init; }
}
