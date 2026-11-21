namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class ImportResultResponse
{
    public int TotalRows { get; init; }
    public int Imported { get; init; }
    public IReadOnlyList<ImportErrorResponse> Errors { get; init; } = [];
}
