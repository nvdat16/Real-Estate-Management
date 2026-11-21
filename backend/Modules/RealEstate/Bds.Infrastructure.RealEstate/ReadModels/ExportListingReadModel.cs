namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class ExportListingReadModel
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string Type { get; init; } = null!;
    public string Status { get; init; } = null!;
    public decimal Price { get; init; }
    public string ProjectCode { get; init; } = null!;
    public string ProjectName { get; init; } = null!;
    public string PropertyCode { get; init; } = null!;
    public string ProvinceName { get; init; } = null!;
    public string DistrictName { get; init; } = null!;
    public string AgentName { get; init; } = null!;
    public string AgentEmail { get; init; } = null!;
    public DateTime CreatedAt { get; init; }
    public DateTime? SubmittedAt { get; init; }
    public DateTime? ReviewedAt { get; init; }
}
