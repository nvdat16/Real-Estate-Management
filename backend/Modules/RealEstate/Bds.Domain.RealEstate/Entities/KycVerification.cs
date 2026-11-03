using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class KycVerification : BaseEntity
{
    public Guid CustomerId { get; private set; }

    public string Status { get; private set; } = null!;

    public string EncryptedIdentity { get; private set; } = null!;

    public string DocumentKey { get; private set; } = null!;

    public string DocumentType { get; private set; } = null!;

    public string DocumentHash { get; private set; } = null!;

    public string Provider { get; private set; } = null!;

    public string? Reason { get; private set; }

    public Guid? ReviewedBy { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public int Version { get; private set; }
}
