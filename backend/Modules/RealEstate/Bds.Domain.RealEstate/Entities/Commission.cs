using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class Commission : BaseEntity
{
    public Guid ContractId { get; private set; }

    public Guid AgentId { get; private set; }

    public decimal Amount { get; private set; }

    public decimal Rate { get; private set; }

    public decimal TransactionValue { get; private set; }

    public string Status { get; private set; } = null!;

    public int Version { get; private set; }

    public DateTime? ApprovedAt { get; private set; }

    public Guid? ApprovedBy { get; private set; }

    public DateTime? PaidAt { get; private set; }

    public Guid? PaidBy { get; private set; }

    public string? PaymentReference { get; private set; }

    public string? CancellationReason { get; private set; }
}
