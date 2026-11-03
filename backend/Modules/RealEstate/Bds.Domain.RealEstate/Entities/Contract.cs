using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class Contract : BaseEntity
{
    public Guid ListingId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid AgentId { get; private set; }

    public Guid PropertyId { get; private set; }

    public string Type { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int? Months { get; private set; }

    public DateTime? StartDate { get; private set; }

    public string Terms { get; private set; } = null!;

    public decimal CommissionRate { get; private set; }

    public decimal CommissionAmount { get; private set; }

    public decimal TransactionValue { get; private set; }

    public string Status { get; private set; } = null!;

    public int Version { get; private set; }

    public string? ContentSnapshot { get; private set; }

    public string? ContentHash { get; private set; }

    public DateTime? CustomerSignedAt { get; private set; }

    public DateTime? AdminSignedAt { get; private set; }

    public string? PdfKey { get; private set; }

    public string? PdfHash { get; private set; }

    public DateTime? RentalReleasedAt { get; private set; }

    public string? CancellationReason { get; private set; }
}
