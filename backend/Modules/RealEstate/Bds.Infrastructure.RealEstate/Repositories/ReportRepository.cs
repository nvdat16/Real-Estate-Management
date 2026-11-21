using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class ReportRepository(IRealEstateConnectionFactory factory) : IReportRepository
{
    public Task<IReadOnlyList<StatusCountReadModel>> CountListingsAsync(ReportFilter filter, CancellationToken ct) =>
        CountAsync("SELECT * FROM realestate.fn_report_listing_status(@Actor,@IsAdmin,@From,@To)", filter, ct);

    public Task<IReadOnlyList<StatusCountReadModel>> CountContractsAsync(ReportFilter filter, CancellationToken ct) =>
        CountAsync("SELECT * FROM realestate.fn_report_contract_status(@Actor,@IsAdmin,@From,@To)", filter, ct);

    public Task<IReadOnlyList<StatusCountReadModel>> CountSignedContractsAsync(ReportFilter filter, CancellationToken ct) =>
        CountAsync("SELECT * FROM realestate.fn_report_signed_contracts(@Actor,@IsAdmin,@From,@To)", filter, ct);

    public Task<IReadOnlyList<StatusCountReadModel>> CountCommissionsAsync(ReportFilter filter, CancellationToken ct) =>
        CountAsync("SELECT * FROM realestate.fn_report_commission_status(@Actor,@IsAdmin,@From,@To)", filter, ct);

    public async Task<IReadOnlyList<PeriodCountReadModel>> CountByPeriodAsync(string kind, string unit, ReportFilter filter, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return (await connection.QueryAsync<PeriodCountReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_report_period(@kind,@actor,@isAdmin,@from,@to,@unit)",
            new { kind, actor = filter.Actor, isAdmin = filter.IsAdmin, from = filter.From, to = filter.To, unit },
            cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<ProjectInventoryReadModel>> GetInventoryAsync(Guid actor, bool isAdmin, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return (await connection.QueryAsync<ProjectInventoryReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_report_project_inventory(@actor,@isAdmin)", new { actor, isAdmin }, cancellationToken: ct))).AsList();
    }

    private async Task<IReadOnlyList<StatusCountReadModel>> CountAsync(string sql, ReportFilter filter, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return (await connection.QueryAsync<StatusCountReadModel>(new CommandDefinition(sql, filter, cancellationToken: ct))).AsList();
    }
}
