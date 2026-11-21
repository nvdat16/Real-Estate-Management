namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class ExportCommissionReadModel
{
    public Guid Id { get; init; }
    public Guid ContractId { get; init; }
    public string AgentName { get; init; } = null!;
    public string AgentEmail { get; init; } = null!;
    public decimal Rate { get; init; }
    public decimal TransactionValue { get; init; }
    public decimal Amount { get; init; }
    public string Status { get; init; } = null!;
    public DateTime CreatedAt { get; init; }
    public DateTime? ApprovedAt { get; init; }
    public DateTime? PaidAt { get; init; }
    public string? PaymentReference { get; init; }
}
