using System.Text;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.Documents;
using Bds.BuildingBlocks.Infrastructure.Storage;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.Services;
using Bds.Service.RealEstate.UseCases.Exports;
using Bds.Service.RealEstate.UseCases.Exports.Commands;
using Bds.Service.RealEstate.UseCases.Exports.Validators;
using Microsoft.Extensions.Options;

namespace Bds.Tests.Unit.Reports;

public sealed class ExportServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"bds-export-{Guid.NewGuid():N}");
    private readonly FakeExportRepository _repository = new();
    private readonly LocalFileStorage _files;

    public ExportServiceTests() => _files = new LocalFileStorage(Options.Create(new StorageOptions { RootPath = _root }));

    private ExportService CreateService() => new(_repository, new NoReports(), new SpreadsheetWriter(), new NoPdf(), _files);

    [Fact]
    public async Task Generated_file_uses_the_requester_scope_and_can_be_downloaded_once_complete()
    {
        var requester = Guid.NewGuid();
        var job = _repository.Add(requester, "listings", "csv", "{\"from\":\"2026-11-01\",\"to\":\"2026-11-30\",\"status\":\"Approved\"}");
        var service = CreateService();
        var actor = new WorkflowActor(requester, "agent@bds.local", false);

        await Assert.ThrowsAsync<AppException>(() => service.DownloadAsync(job.Id, actor, default));
        await service.GenerateAsync(job.Id, default);

        Assert.Equal(requester, _repository.LastFilter!.Actor);
        Assert.False(_repository.LastFilter.IsAdmin);
        Assert.Equal("Approved", _repository.LastStatus);
        Assert.Equal(ExportRules.MaxRows + 1, _repository.LastLimit);
        var document = await service.DownloadAsync(job.Id, actor, default);
        await using var content = document.Content;
        using var reader = new StreamReader(content, Encoding.UTF8);
        var text = await reader.ReadToEndAsync();
        Assert.Equal("text/csv", document.ContentType);
        Assert.Equal("listings-20261101-20261130.csv", document.FileName);
        Assert.Contains("Căn hộ 'A", text);
        Assert.Equal(1, _repository.Jobs[job.Id].RowCount);
    }

    [Fact]
    public async Task Retried_job_does_not_create_a_second_file()
    {
        var job = _repository.Add(Guid.NewGuid(), "commissions", "xlsx", "{\"from\":\"2026-11-01\",\"to\":\"2026-11-30\"}");
        var service = CreateService();

        await service.GenerateAsync(job.Id, default);
        await service.GenerateAsync(job.Id, default);

        Assert.Single(Directory.GetFiles(Path.Combine(_root, "private")));
    }

    [Fact]
    public async Task Failed_export_and_tampered_file_cannot_be_downloaded()
    {
        var requester = Guid.NewGuid();
        var actor = new WorkflowActor(requester, "a@bds.local", false);
        var failed = _repository.Add(requester, "listings", "csv", "{\"from\":\"2026-11-01\",\"to\":\"2026-11-30\"}", status: "Failed");
        var business = await Assert.ThrowsAsync<AppException>(() => CreateService().DownloadAsync(failed.Id, actor, default));
        Assert.Equal(ErrorType.BusinessRule, business.Type);

        var job = _repository.Add(requester, "listings", "csv", "{\"from\":\"2026-11-01\",\"to\":\"2026-11-30\"}");
        await CreateService().GenerateAsync(job.Id, default);
        await File.AppendAllTextAsync(Directory.GetFiles(Path.Combine(_root, "private")).Single(), "x");
        var conflict = await Assert.ThrowsAsync<AppException>(() => CreateService().DownloadAsync(job.Id, actor, default));
        Assert.Equal(ErrorType.Conflict, conflict.Type);
    }

    [Theory]
    [InlineData("listings", "xlsx", "Approved", true)]
    [InlineData("Contracts", "CSV", null, true)]
    [InlineData("dashboard", "pdf", null, true)]
    [InlineData("dashboard", "xlsx", null, false)]
    [InlineData("listings", "pdf", null, false)]
    [InlineData("commissions", "csv", "Approvedd", false)]
    [InlineData("users", "csv", null, false)]
    public void Export_request_validation_checks_type_format_and_status(string type, string format, string? status, bool valid)
    {
        var result = new CreateExportValidator().Validate(new CreateExportCommand(
            new CreateExportRequest { Type = type, Format = format, Status = status }, new WorkflowActor(Guid.NewGuid(), "a@b.c", true)));
        Assert.Equal(valid, result.IsValid);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }

    private sealed class FakeExportRepository : IExportRepository
    {
        public Dictionary<Guid, ExportJobReadModel> Jobs { get; } = [];
        public ReportFilter? LastFilter { get; private set; }
        public string? LastStatus { get; private set; }
        public int LastLimit { get; private set; }

        public ExportJobReadModel Add(Guid requester, string type, string format, string filters, string status = "Pending")
        {
            var job = new ExportJobReadModel { Id = Guid.NewGuid(), RequestedBy = requester, Type = type, Format = format, Filters = filters, Status = status };
            Jobs[job.Id] = job;
            return job;
        }

        public Task<ExportJobReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct) =>
            Task.FromResult(Jobs.TryGetValue(id, out var job) && (isAdmin || job.RequestedBy == actor) ? job : null);

        public Task<bool> CompleteAsync(Guid id, string key, string hash, string fileName, int rows, bool truncated, CancellationToken ct)
        {
            var job = Jobs[id];
            if (job.FileKey is not null) return Task.FromResult(false);
            Jobs[id] = new ExportJobReadModel
            {
                Id = id, RequestedBy = job.RequestedBy, IsAdmin = job.IsAdmin, Type = job.Type, Format = job.Format, Filters = job.Filters,
                Status = "Completed", FileKey = key, FileHash = hash, FileName = fileName, RowCount = rows, Truncated = truncated,
            };
            return Task.FromResult(true);
        }

        public Task<IReadOnlyList<ExportListingReadModel>> GetListingsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct)
        {
            (LastFilter, LastStatus, LastLimit) = (filter, status, limit);
            return Task.FromResult<IReadOnlyList<ExportListingReadModel>>([new()
            {
                Id = Guid.NewGuid(), Title = "Căn hộ 'A", Type = "Sale", Status = "Approved", Price = 1_000_000_000m, ProjectCode = "DA-01",
                ProjectName = "Dự án", PropertyCode = "A101", ProvinceName = "Hà Nội", DistrictName = "Cầu Giấy",
                AgentName = "Môi giới", AgentEmail = "agent@bds.local", CreatedAt = DateTime.UtcNow,
            }]);
        }

        public Task<IReadOnlyList<ExportCommissionReadModel>> GetCommissionsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ExportCommissionReadModel>>([]);

        public Task<IReadOnlyList<ExportContractReadModel>> GetContractsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ExportContractReadModel>>([]);

        public Task<ExportWriteResult> CreateAsync(Guid id, Guid actor, bool isAdmin, string type, string format, string filters, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<(IReadOnlyList<ExportJobReadModel> Items, int Total)> SearchAsync(Guid actor, string? type, PageOptions paging, CancellationToken ct) =>
            throw new NotSupportedException();
    }

    private sealed class NoReports : IReportService
    {
        public Task<DashboardResponse> GetDashboardAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct) => throw new NotSupportedException();
        public Task<PeriodReportResponse> GetListingReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct) => throw new NotSupportedException();
        public Task<PeriodReportResponse> GetContractReportAsync(ReportRequest request, WorkflowActor actor, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class NoPdf : IPdfRenderer
    {
        public byte[] Render(string title, IReadOnlyList<(string Heading, string Content)> sections) => throw new NotSupportedException();
    }
}
