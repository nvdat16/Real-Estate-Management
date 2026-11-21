namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class ExportContractReadModel
{
    public Guid Id { get; init; }
    public string Type { get; init; } = null!;
    public string Status { get; init; } = null!;
    public decimal Price { get; init; }
    public int? Months { get; init; }
    public decimal TransactionValue { get; init; }
    public decimal CommissionRate { get; init; }
    public decimal CommissionAmount { get; init; }
    public string ProjectCode { get; init; } = null!;
    public string PropertyCode { get; init; } = null!;
    public string CustomerName { get; init; } = null!;
    public string CustomerEmail { get; init; } = null!;
    public string AgentName { get; init; } = null!;
    public DateTime CreatedAt { get; init; }
    public DateTime? SignedAt { get; init; }
}
