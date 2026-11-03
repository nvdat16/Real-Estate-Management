namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class ContractResponse
{
    public Guid Id { get; init; }
    public Guid ListingId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid AgentId { get; init; }
    public Guid PropertyId { get; init; }
    public string Type { get; init; } = null!;
    public decimal Price { get; init; }
    public int? Months { get; init; }
    public DateTime? StartDate { get; init; }
    public string Terms { get; init; } = null!;
    public decimal CommissionRate { get; init; }
    public decimal CommissionAmount { get; init; }
    public decimal TransactionValue { get; init; }
    public string Status { get; init; } = null!;
    public int Version { get; init; }
    public string? ContentSnapshot { get; init; }
    public string? ContentHash { get; init; }
    public DateTime? CustomerSignedAt { get; init; }
    public DateTime? AdminSignedAt { get; init; }
    public string? PdfHash { get; init; }
    public DateTime? RentalReleasedAt { get; init; }

    public string? CancellationReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public Guid CustomerUserId { get; init; }
    public string CustomerName { get; init; } = null!;
    public string CustomerEmail { get; init; } = null!;
    public Guid AgentUserId { get; init; }
    public string AgentName { get; init; } = null!;
    public string AgentEmail { get; init; } = null!;
}
