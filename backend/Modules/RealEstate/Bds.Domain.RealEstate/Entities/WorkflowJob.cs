using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class WorkflowJob : BaseEntity
{
    public string Kind { get; private set; } = null!;

    public Guid ResourceId { get; private set; }

    public string Payload { get; private set; } = null!;

    public string Status { get; private set; } = null!;

    public int Attempts { get; private set; }

    public DateTime NextAttemptAt { get; private set; }

    public DateTime? LockedUntil { get; private set; }

    public DateTime? CompletedAt { get; private set; }
}
