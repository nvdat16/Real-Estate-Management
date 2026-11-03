namespace Bds.Infrastructure.RealEstate.ReadModels;

public class InvoiceReadModel
{
    public Guid Id { get; init; }
    public Guid ContractId { get; init; }
    public string Code { get; init; } = null!;
    public decimal Amount { get; init; }
    public string Description { get; init; } = null!;
    public string Status { get; init; } = null!;
    public int Version { get; init; }
    public DateTime? IssuedAt { get; init; }
    public DateTime? PaidAt { get; init; }
    public string? PaymentReference { get; init; }
    public string? CancellationReason { get; init; }
    public string? PdfHash { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public Guid AgentUserId { get; init; }
    public Guid CustomerUserId { get; init; }
}
