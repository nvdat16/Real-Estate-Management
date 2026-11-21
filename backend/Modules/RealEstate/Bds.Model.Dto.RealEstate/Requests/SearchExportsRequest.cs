namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class SearchExportsRequest : PagedRequest
{
    public string? Type { get; init; }
}
