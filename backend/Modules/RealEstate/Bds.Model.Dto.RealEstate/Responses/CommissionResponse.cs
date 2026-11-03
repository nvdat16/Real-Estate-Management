namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class CommissionResponse
{
    public Guid Id { get; init; }
    public Guid ContractId { get; init; }
    public Guid AgentId { get; init; }
    public decimal Amount { get; init; }
    public decimal Rate { get; init; }
    public decimal TransactionValue { get; init; }
    public string Status { get; init; } = null!;
    public int Version { get; init; }
    public DateTime? ApprovedAt { get; init; }
    public Guid? ApprovedBy { get; init; }
    public DateTime? PaidAt { get; init; }
    public Guid? PaidBy { get; init; }
    public string? PaymentReference { get; init; }
    public string? CancellationReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public Guid AgentUserId { get; init; }
    public Guid CustomerUserId { get; init; }
}
