namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class ImportErrorResponse
{
    public int Row { get; init; }
    public string Field { get; init; } = null!;
    public string Message { get; init; } = null!;
}
