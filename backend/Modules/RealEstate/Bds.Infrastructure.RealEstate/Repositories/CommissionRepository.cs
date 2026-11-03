using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.BuildingBlocks.Application.Models;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class CommissionRepository(IRealEstateConnectionFactory factory) : ICommissionRepository
{
    public async Task<CommissionReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<CommissionReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_commission_get_by_id(@id,@actor,@isAdmin)", new { id, actor, isAdmin }, cancellationToken: ct));
    }

    public async Task<(IReadOnlyList<CommissionReadModel> Items, int Total)> SearchAsync(Guid actor, bool isAdmin, string? status, string? keyword, PageOptions paging, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        var rows = (await connection.QueryAsync<SearchRow>(new CommandDefinition(
            "SELECT * FROM realestate.fn_commission_search(@actor,@isAdmin,@status,@keyword,@sort,@desc,@limit,@offset)",
            new { actor, isAdmin, status, keyword, sort = paging.SortBy, desc = paging.Descending, limit = paging.PageSize, offset = paging.Offset }, cancellationToken: ct))).AsList();
        return (rows, rows.Count == 0 ? 0 : (int)rows[0].TotalCount);
    }

    public async Task<WorkflowWriteResult> WriteAsync(string action, Guid id, Guid actor, bool isAdmin, string payload, CancellationToken ct) =>
        (WorkflowWriteResult)await ProcedureCaller.CallAsync(factory, "realestate.sp_commission_write",
            new DynamicParameters(new { p_action = action, p_id = id, p_actor = actor, p_admin = isAdmin, p_data = payload }), ct);

    private sealed class SearchRow : CommissionReadModel
    {
        public long TotalCount { get; init; }
    }
}
