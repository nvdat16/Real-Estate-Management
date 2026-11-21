namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class ProjectInventoryReadModel
{
    public Guid ProjectId { get; init; }
    public string Code { get; init; } = null!;
    public string Name { get; init; } = null!;
    public long Total { get; init; }
    public long Available { get; init; }
    public long Reserved { get; init; }
    public long Sold { get; init; }
    public long Rented { get; init; }
}
