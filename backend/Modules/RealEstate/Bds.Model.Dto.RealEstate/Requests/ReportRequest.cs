namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class ReportRequest
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public string? GroupBy { get; init; }
}
