using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class ExportRepository(IRealEstateConnectionFactory factory) : IExportRepository
{
    public async Task<ExportWriteResult> CreateAsync(Guid id, Guid actor, bool isAdmin, string type, string format, string filters, CancellationToken ct) =>
        (ExportWriteResult)await ProcedureCaller.CallAsync(factory, "realestate.sp_export_create", new DynamicParameters(new
        {
            p_id = id, p_actor = actor, p_admin = isAdmin, p_type = type, p_format = format, p_filters = filters,
        }), ct);

    public async Task<ExportJobReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<ExportJobReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_export_job_get(@id,@actor,@isAdmin)", new { id, actor, isAdmin }, cancellationToken: ct));
    }

    public async Task<(IReadOnlyList<ExportJobReadModel> Items, int Total)> SearchAsync(Guid actor, string? type, PageOptions paging, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        var rows = (await connection.QueryAsync<SearchRow>(new CommandDefinition(
            "SELECT * FROM realestate.fn_export_job_search(@actor,@type,@limit,@offset)",
            new { actor, type, limit = paging.PageSize, offset = paging.Offset }, cancellationToken: ct))).AsList();
        return (rows, rows.Count == 0 ? 0 : (int)rows[0].TotalCount);
    }

    public async Task<bool> CompleteAsync(Guid id, string key, string hash, string fileName, int rows, bool truncated, CancellationToken ct) =>
        await ProcedureCaller.CallAsync(factory, "realestate.sp_export_complete", new DynamicParameters(new
        {
            p_id = id, p_key = key, p_hash = hash, p_name = fileName, p_rows = rows, p_truncated = truncated,
        }), ct) == 0;

    public Task<IReadOnlyList<ExportListingReadModel>> GetListingsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct) =>
        QueryAsync<ExportListingReadModel>("fn_export_listings", filter, status, limit, ct);

    public Task<IReadOnlyList<ExportContractReadModel>> GetContractsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct) =>
        QueryAsync<ExportContractReadModel>("fn_export_contracts", filter, status, limit, ct);

    public Task<IReadOnlyList<ExportCommissionReadModel>> GetCommissionsAsync(ReportFilter filter, string? status, int limit, CancellationToken ct) =>
        QueryAsync<ExportCommissionReadModel>("fn_export_commissions", filter, status, limit, ct);

    private async Task<IReadOnlyList<T>> QueryAsync<T>(string function, ReportFilter filter, string? status, int limit, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return (await connection.QueryAsync<T>(new CommandDefinition(
            $"SELECT * FROM realestate.{function}(@actor,@isAdmin,@from,@to,@status,@limit)",
            new { actor = filter.Actor, isAdmin = filter.IsAdmin, from = filter.From, to = filter.To, status, limit },
            cancellationToken: ct))).AsList();
    }

    private sealed class SearchRow : ExportJobReadModel
    {
        public long TotalCount { get; init; }
    }
}
