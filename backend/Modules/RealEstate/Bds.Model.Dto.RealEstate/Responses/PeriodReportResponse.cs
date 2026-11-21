namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class PeriodReportResponse
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public string GroupBy { get; init; } = null!;
    public long Total { get; init; }
    public IReadOnlyList<StatusCountResponse> ByStatus { get; init; } = [];
    public IReadOnlyList<StatusCountResponse> ByType { get; init; } = [];
    public IReadOnlyList<PeriodCountResponse> Timeline { get; init; } = [];
    public DateTime GeneratedAt { get; init; }
}
