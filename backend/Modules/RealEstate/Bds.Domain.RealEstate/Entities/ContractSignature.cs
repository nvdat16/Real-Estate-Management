using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class ContractSignature : BaseEntity
{
    public Guid ContractId { get; private set; }

    public Guid UserId { get; private set; }

    public string Side { get; private set; } = null!;

    public int Version { get; private set; }

    public string ContentHash { get; private set; } = null!;

    public DateTime SignedAt { get; private set; }
}
