namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class WorkflowPaymentRequest
{
    public int Version { get; init; }
    public string Reference { get; init; } = "";
}
