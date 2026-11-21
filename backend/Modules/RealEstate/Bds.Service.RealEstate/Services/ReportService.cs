using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.UseCases.Reports;

namespace Bds.Service.RealEstate.Services;

public sealed class ReportService(IReportRepository repository, ICacheService cache) : IReportService
{
    public Task<DashboardResponse> GetDashboardAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var (from, to) = ReportRules.ResolveRange(request.From, request.To);
        return cache.GetOrCreateAsync(ReportRules.CacheKey("dashboard", actor, from, to), ReportRules.CacheDuration, async token =>
        {
            var filter = ReportRules.ToFilter(actor, from, to);
            return ReportMapping.ToDashboard(from, to,
                await repository.CountListingsAsync(filter, token),
                await repository.CountContractsAsync(filter, token),
                await repository.CountSignedContractsAsync(filter, token),
                await repository.CountCommissionsAsync(filter, token),
                await repository.GetInventoryAsync(actor.UserId, actor.IsAdmin, token));
        }, ct);
    }

    public Task<PeriodReportResponse> GetListingReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct) =>
        GetPeriodReportAsync("listings", request, actor, repository.CountListingsAsync, ReportRules.ListingStatuses, ct);

    public Task<PeriodReportResponse> GetContractReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct) =>
        GetPeriodReportAsync("contracts", request, actor, repository.CountContractsAsync, ReportRules.ContractStatuses, ct);

    private Task<PeriodReportResponse> GetPeriodReportAsync(string kind, ReportRequest request, WorkflowActor actor,
        Func<ReportFilter, CancellationToken, Task<IReadOnlyList<StatusCountReadModel>>> count,
        IEnumerable<string> statuses, CancellationToken ct)
    {
        var (from, to) = ReportRules.ResolveRange(request.From, request.To);
        var unit = ReportRules.ResolveGroupBy(request.GroupBy);
        return cache.GetOrCreateAsync(ReportRules.CacheKey(kind, actor, from, to, unit), ReportRules.CacheDuration, async token =>
        {
            var filter = ReportRules.ToFilter(actor, from, to);
            return ReportMapping.ToPeriodReport(from, to, unit,
                await count(filter, token),
                await repository.CountByPeriodAsync(kind, unit, filter, token),
                statuses);
        }, ct);
    }
}
