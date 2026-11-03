using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class ContractOtp : BaseEntity
{
    public Guid ContractId { get; private set; }

    public Guid UserId { get; private set; }

    public int Version { get; private set; }

    public string ContentHash { get; private set; } = null!;

    public string Hash { get; private set; } = null!;

    public DateTime ExpiresAt { get; private set; }

    public int Attempts { get; private set; }

    public DateTime? UsedAt { get; private set; }
}
