using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.BuildingBlocks.Application.Models;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class ContractRepository(IRealEstateConnectionFactory factory) : IContractRepository
{
    public async Task<ContractReadModel?> GetByIdAsync(Guid id, Guid actor, bool isAdmin, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<ContractReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_contract_get_by_id(@id,@actor,@isAdmin)", new { id, actor, isAdmin }, cancellationToken: ct));
    }

    public async Task<(IReadOnlyList<ContractReadModel> Items, int Total)> SearchAsync(Guid actor, bool isAdmin, string? status, string? keyword, PageOptions paging, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        var rows = (await connection.QueryAsync<SearchRow>(new CommandDefinition(
            "SELECT * FROM realestate.fn_contract_search(@actor,@isAdmin,@status,@keyword,@sort,@desc,@limit,@offset)",
            new { actor, isAdmin, status, keyword, sort = paging.SortBy, desc = paging.Descending, limit = paging.PageSize, offset = paging.Offset }, cancellationToken: ct))).AsList();
        return (rows, rows.Count == 0 ? 0 : (int)rows[0].TotalCount);
    }

    public async Task<WorkflowWriteResult> WriteAsync(string action, Guid id, Guid actor, bool isAdmin, string payload, CancellationToken ct) =>
        (WorkflowWriteResult)await ProcedureCaller.CallAsync(factory, "realestate.sp_contract_write",
            new DynamicParameters(new { p_action = action, p_id = id, p_actor = actor, p_admin = isAdmin, p_data = payload }), ct);

    private sealed class SearchRow : ContractReadModel
    {
        public long TotalCount { get; init; }
    }
}
