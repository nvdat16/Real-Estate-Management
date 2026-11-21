using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.Caching;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Service.RealEstate.Services;
using Bds.Service.RealEstate.UseCases.Reports;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Bds.Tests.Unit.Reports;

public sealed class ReportServiceTests
{
    private static readonly ReportRequest November = new() { From = new DateOnly(2026, 11, 1), To = new DateOnly(2026, 11, 30) };
    private readonly FakeReportRepository _repository = new();

    private ReportService CreateService() => new(_repository, new DistributedCacheService(
        new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())), NullLogger<DistributedCacheService>.Instance));

    private static WorkflowActor Agent() => new(Guid.NewGuid(), "agent@bds.local", false);
    private static WorkflowActor Admin() => new(Guid.NewGuid(), "admin@bds.local", true);

    [Fact]
    public async Task Dashboard_sums_counts_and_lists_every_known_status()
    {
        var dashboard = await CreateService().GetDashboardAsync(November, Agent(), default);

        Assert.Equal(6, dashboard.TotalListings);
        Assert.Equal(ReportRules.ListingStatuses, dashboard.ListingsByStatus.Select(x => x.Status));
        Assert.Equal(5, dashboard.ListingsByStatus.Single(x => x.Status == "Approved").Count);
        Assert.Equal(0, dashboard.ListingsByStatus.Single(x => x.Status == "Closed").Count);
        Assert.Equal(2, dashboard.SignedContracts);
        Assert.Equal(3_000_000_000m, dashboard.SignedValue);
        Assert.Equal(25_000_000m, dashboard.CommissionsByStatus.Single(x => x.Status == "Pending").Amount);
        Assert.Equal(new DateOnly(2026, 11, 1), dashboard.From);
    }

    [Fact]
    public async Task Range_is_converted_from_vietnam_days_to_a_utc_half_open_interval()
    {
        await CreateService().GetDashboardAsync(November, Agent(), default);

        var filter = _repository.Filters.First();
        Assert.Equal(new DateTime(2026, 10, 31, 17, 0, 0, DateTimeKind.Utc), filter.From);
        Assert.Equal(new DateTime(2026, 11, 30, 17, 0, 0, DateTimeKind.Utc), filter.To);
        Assert.Equal(DateTimeKind.Utc, filter.From.Kind);
    }

    [Fact]
    public async Task Results_are_cached_per_agent_and_shared_between_admins()
    {
        var service = CreateService();
        var agent = Agent();

        await service.GetDashboardAsync(November, agent, default);
        await service.GetDashboardAsync(November, agent, default);
        Assert.Equal(1, _repository.DashboardCalls);

        await service.GetDashboardAsync(November, Agent(), default);
        Assert.Equal(2, _repository.DashboardCalls);

        await service.GetDashboardAsync(November, Admin(), default);
        await service.GetDashboardAsync(November, Admin(), default);
        Assert.Equal(3, _repository.DashboardCalls);
        Assert.True(_repository.Filters.Last().IsAdmin);
    }

    [Fact]
    public async Task Period_report_groups_by_requested_unit_and_type()
    {
        var report = await CreateService().GetListingReportAsync(
            new ReportRequest { From = November.From, To = November.To, GroupBy = "WEEK" }, Agent(), default);

        Assert.Equal("week", report.GroupBy);
        Assert.Equal("week", _repository.LastUnit);
        Assert.Equal(4, report.ByType.Single(x => x.Status == "Sale").Count);
        Assert.Equal(2, report.ByType.Single(x => x.Status == "Rent").Count);
        Assert.Equal(new DateOnly(2026, 11, 2), report.Timeline.Single().Period);
    }

    [Theory]
    [InlineData("2026-11-30", "2026-11-01", false)]
    [InlineData("2023-01-01", "2026-12-31", false)]
    [InlineData("2024-01-01", "2026-12-31", true)]
    [InlineData("2026-11-01", "2026-11-01", true)]
    public void Range_validation_rejects_reversed_or_too_long_periods(string from, string to, bool valid) =>
        Assert.Equal(valid, ReportRules.IsValidRange(DateOnly.Parse(from), DateOnly.Parse(to)));

    private sealed class FakeReportRepository : IReportRepository
    {
        public List<ReportFilter> Filters { get; } = [];
        public int DashboardCalls { get; private set; }
        public string? LastUnit { get; private set; }

        public Task<IReadOnlyList<StatusCountReadModel>> CountListingsAsync(ReportFilter filter, CancellationToken ct)
        {
            Filters.Add(filter);
            return Rows(("Approved", "Sale", 3, 0m), ("Approved", "Rent", 2, 0m), ("Draft", "Sale", 1, 0m));
        }

        public Task<IReadOnlyList<StatusCountReadModel>> CountContractsAsync(ReportFilter filter, CancellationToken ct) =>
            Rows(("Signed", "Sale", 2, 3_000_000_000m), ("Draft", "Rent", 1, 120_000_000m));

        public Task<IReadOnlyList<StatusCountReadModel>> CountSignedContractsAsync(ReportFilter filter, CancellationToken ct) =>
            Rows(("Signed", "Sale", 2, 3_000_000_000m));

        public Task<IReadOnlyList<StatusCountReadModel>> CountCommissionsAsync(ReportFilter filter, CancellationToken ct) =>
            Rows(("Pending", null, 1, 25_000_000m));

        public Task<IReadOnlyList<PeriodCountReadModel>> CountByPeriodAsync(string kind, string unit, ReportFilter filter, CancellationToken ct)
        {
            LastUnit = unit;
            return Task.FromResult<IReadOnlyList<PeriodCountReadModel>>([new() { Period = new DateTime(2026, 11, 2), Status = "Approved", Total = 5 }]);
        }

        public Task<IReadOnlyList<ProjectInventoryReadModel>> GetInventoryAsync(Guid actor, bool isAdmin, CancellationToken ct)
        {
            DashboardCalls++;
            return Task.FromResult<IReadOnlyList<ProjectInventoryReadModel>>(
                [new() { ProjectId = Guid.NewGuid(), Code = "DA-01", Name = "Dự án A", Total = 3, Available = 1, Sold = 2 }]);
        }

        private static Task<IReadOnlyList<StatusCountReadModel>> Rows(params (string Status, string? Type, long Total, decimal Amount)[] rows) =>
            Task.FromResult<IReadOnlyList<StatusCountReadModel>>(rows
                .Select(r => new StatusCountReadModel { Status = r.Status, Type = r.Type, Total = r.Total, Amount = r.Amount }).ToList());
    }
}
