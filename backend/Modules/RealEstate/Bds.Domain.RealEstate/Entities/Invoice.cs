using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class Invoice : BaseEntity
{
    public Guid ContractId { get; private set; }

    public string Code { get; private set; } = null!;

    public decimal Amount { get; private set; }

    public string Description { get; private set; } = null!;

    public string Status { get; private set; } = null!;

    public int Version { get; private set; }

    public DateTime? IssuedAt { get; private set; }

    public DateTime? PaidAt { get; private set; }

    public string? PaymentReference { get; private set; }

    public string? CancellationReason { get; private set; }

    public string? PdfKey { get; private set; }

    public string? PdfHash { get; private set; }
}
