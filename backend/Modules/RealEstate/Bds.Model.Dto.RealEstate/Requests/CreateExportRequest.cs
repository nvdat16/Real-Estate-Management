namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class CreateExportRequest
{
    public string Type { get; init; } = null!;
    public string Format { get; init; } = null!;
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public string? Status { get; init; }
}
