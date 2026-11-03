namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class SearchWorkflowRequest : PagedRequest
{
    public string? Status { get; init; }
    public string? Keyword { get; init; }
}
