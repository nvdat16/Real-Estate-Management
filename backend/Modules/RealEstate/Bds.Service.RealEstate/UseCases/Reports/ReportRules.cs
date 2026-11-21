using Bds.BuildingBlocks.Application.Models;
using Bds.Domain.RealEstate.Enums;
using Bds.Infrastructure.RealEstate.ReadModels;

namespace Bds.Service.RealEstate.UseCases.Reports;

public static class ReportRules
{
    public const int DefaultDays = 30;
    public const int MaxDays = 1096;
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);
    public static readonly string[] GroupByUnits = ["day", "week", "month"];
    public static readonly string[] ListingStatuses = Enum.GetNames<ListingStatus>();
    public static readonly string[] ListingTypes = Enum.GetNames<ListingType>();
    public static readonly string[] ContractStatuses = ["Draft", "PendingSigning", "Signed", "Cancelled"];
    public static readonly string[] CommissionStatuses = ["Pending", "Approved", "Paid", "Cancelled"];

    // Report days follow Vietnam local time (UTC+7), the same offset used by the PDF templates.
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow + VietnamOffset);

    public static DateTime ToLocal(DateTime utc) => utc + VietnamOffset;

    public static (DateOnly From, DateOnly To) ResolveRange(DateOnly? from, DateOnly? to)
    {
        var end = to ?? Today();
        return (from ?? end.AddDays(-(DefaultDays - 1)), end);
    }

    public static bool IsValidRange(DateOnly? from, DateOnly? to)
    {
        var (start, end) = ResolveRange(from, to);
        return start <= end && end.DayNumber - start.DayNumber < MaxDays;
    }

    public static string ResolveGroupBy(string? groupBy) => groupBy?.Trim().ToLowerInvariant() ?? "month";

    public static ReportFilter ToFilter(WorkflowActor actor, DateOnly from, DateOnly to) =>
        new(actor.UserId, actor.IsAdmin, ToUtc(from), ToUtc(to.AddDays(1)));

    // Admins see the same data, so they share one cache entry per range.
    public static string CacheKey(string report, WorkflowActor actor, DateOnly from, DateOnly to, string unit = "") =>
        $"reports:{report}:{(actor.IsAdmin ? "admin" : actor.UserId.ToString("N"))}:{from:yyyyMMdd}:{to:yyyyMMdd}:{unit}";

    private static DateTime ToUtc(DateOnly date) =>
        DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue) - VietnamOffset, DateTimeKind.Utc);
}
