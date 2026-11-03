namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class WorkflowDocument
{
    public string? FileKey { get; init; }
    public string? FileHash { get; init; }
    public string ContentType { get; init; } = null!;
}
