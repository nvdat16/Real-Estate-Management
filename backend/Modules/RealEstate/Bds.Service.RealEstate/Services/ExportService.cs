using System.Security.Cryptography;
using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.Templates;
using Bds.Service.RealEstate.UseCases.Exports;
using Bds.Service.RealEstate.UseCases.Reports;

namespace Bds.Service.RealEstate.Services;

public sealed class ExportService(IExportRepository repository, IReportService reports, ISpreadsheetWriter spreadsheets,
    IPdfRenderer pdf, IFileStorage files) : IExportService
{
    public async Task<ExportJobResponse> CreateAsync(CreateExportRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var (from, to) = ReportRules.ResolveRange(request.From, request.To);
        var filters = new ExportFilters(from, to, string.IsNullOrWhiteSpace(request.Status) ? null : request.Status.Trim());
        var id = Guid.CreateVersion7();
        ExportRules.EnsureSuccess(await repository.CreateAsync(id, actor.UserId, actor.IsAdmin,
            ExportRules.Normalize(request.Type), ExportRules.Normalize(request.Format), JsonSerializer.Serialize(filters, ExportMapping.Json), ct));
        return await GetAsync(id, actor, ct);
    }

    public async Task<ExportJobResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct) =>
        ExportMapping.ToResponse(await repository.GetByIdAsync(id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound(ExportRules.NotFoundMessage));

    public async Task<PagedResult<ExportJobResponse>> SearchAsync(SearchExportsRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var type = string.IsNullOrWhiteSpace(request.Type) ? null : ExportRules.Normalize(request.Type);
        var (rows, total) = await repository.SearchAsync(actor.UserId, type,
            new PageOptions(request.Page, request.PageSize, request.SortBy, request.Descending), ct);
        return new(rows.Select(ExportMapping.ToResponse).ToList(), request.Page, request.PageSize, total);
    }

    public async Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct)
    {
        var job = await repository.GetByIdAsync(id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound(ExportRules.NotFoundMessage);
        ExportRules.EnsureDownloadable(job.Status);

        var stream = await files.OpenReadAsync(job.FileKey!, false, ct);
        try
        {
            var hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, ct));
            if (hash != job.FileHash) throw AppException.Conflict("Tệp không khớp mã kiểm tra toàn vẹn.");
            stream.Position = 0;
            return new(stream, ExportRules.ContentType(job.Format), job.FileName!, hash);
        }
        catch
        {
            await stream.DisposeAsync();
            throw;
        }
    }

    public async Task GenerateAsync(Guid id, CancellationToken ct)
    {
        var job = await repository.GetByIdAsync(id, Guid.Empty, true, ct);
        if (job is null || job.FileKey is not null) return;

        // The file is built with the requester's scope captured when the export was created.
        var filters = ExportMapping.Filters(job);
        var actor = new WorkflowActor(job.RequestedBy, "", job.IsAdmin);
        var filter = ReportRules.ToFilter(actor, filters.From, filters.To);
        var (content, rows, truncated) = job.Type switch
        {
            "listings" => Sheet(job.Format, "Tin đăng", ExportMapping.ListingHeaders,
                await repository.GetListingsAsync(filter, filters.Status, ExportRules.MaxRows + 1, ct), ExportMapping.ToRow),
            "contracts" => Sheet(job.Format, "Hợp đồng", ExportMapping.ContractHeaders,
                await repository.GetContractsAsync(filter, filters.Status, ExportRules.MaxRows + 1, ct), ExportMapping.ToRow),
            "commissions" => Sheet(job.Format, "Hoa hồng", ExportMapping.CommissionHeaders,
                await repository.GetCommissionsAsync(filter, filters.Status, ExportRules.MaxRows + 1, ct), ExportMapping.ToRow),
            "dashboard" => await DashboardAsync(filters, actor, ct),
            _ => throw new InvalidOperationException($"Unknown export type '{job.Type}'."),
        };

        var file = await files.SaveAsync(new MemoryStream(content), "." + job.Format, ExportRules.ContentType(job.Format), false, ct);
        if (!await repository.CompleteAsync(job.Id, file.Key, file.Sha256, ExportRules.FileName(job.Type, filters, job.Format), rows, truncated, ct))
            await files.DeleteAsync(file.Key, false, ct);
    }

    private (byte[] Content, int Rows, bool Truncated) Sheet<T>(string format, string sheetName, IReadOnlyList<string> headers,
        IReadOnlyList<T> rows, Func<T, IReadOnlyList<object?>> map)
    {
        var included = rows.Take(ExportRules.MaxRows).ToList();
        return (spreadsheets.Write(ExportRules.SpreadsheetFormatOf(format), sheetName, headers, included.Select(map)),
            included.Count, rows.Count > ExportRules.MaxRows);
    }

    private async Task<(byte[] Content, int Rows, bool Truncated)> DashboardAsync(ExportFilters filters, WorkflowActor actor, CancellationToken ct)
    {
        var report = await reports.GetDashboardAsync(new ReportRequest { From = filters.From, To = filters.To }, actor, ct);
        return (pdf.Render(ReportTemplate.Title, ReportTemplate.Build(report, actor.IsAdmin)), 1, false);
    }
}
