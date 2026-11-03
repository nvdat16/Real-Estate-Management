namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class WorkflowReasonRequest
{
    public int Version { get; init; }
    public string Reason { get; init; } = "";
}
