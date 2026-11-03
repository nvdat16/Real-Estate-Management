namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class WorkflowJobReadModel
{
    public Guid Id { get; init; }
    public string Kind { get; init; } = null!;
    public Guid ResourceId { get; init; }
    public string Payload { get; init; } = null!;
    public int Attempts { get; init; }
}
