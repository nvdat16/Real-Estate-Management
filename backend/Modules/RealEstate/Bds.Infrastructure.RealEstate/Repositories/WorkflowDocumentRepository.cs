using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class WorkflowDocumentRepository(IRealEstateConnectionFactory factory) : IWorkflowDocumentRepository
{
    public async Task<WorkflowDocument?> GetAsync(string kind, Guid id, Guid actor, bool isAdmin, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<WorkflowDocument>(new CommandDefinition(
            "SELECT * FROM realestate.fn_workflow_document(@kind,@id,@actor,@isAdmin)", new { kind, id, actor, isAdmin }, cancellationToken: ct));
    }
    public async Task<bool> AttachAsync(string kind, Guid id, string key, string hash, CancellationToken ct) =>
        await ProcedureCaller.CallAsync(factory, "realestate.sp_workflow_pdf_attach", new DynamicParameters(new { p_kind = kind, p_id = id, p_key = key, p_hash = hash }), ct) == 0;
    public async Task<IReadOnlyList<WorkflowJobReadModel>> PendingAsync(CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return (await connection.QueryAsync<WorkflowJobReadModel>(new CommandDefinition("SELECT * FROM realestate.fn_workflow_jobs()", cancellationToken: ct))).AsList();
    }
    public async Task<WorkflowJobReadModel?> GetJobAsync(Guid id, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<WorkflowJobReadModel>(new CommandDefinition(
            "SELECT * FROM realestate.fn_workflow_job_get(@id)", new { id }, cancellationToken: ct));
    }
    public async Task<bool> ClaimAsync(Guid id, CancellationToken ct) =>
        await ProcedureCaller.CallAsync(factory, "realestate.sp_workflow_job_claim", new DynamicParameters(new { p_id = id }), ct) == 0;
    public async Task CompleteAsync(Guid id, bool success, CancellationToken ct) =>
        _ = await ProcedureCaller.CallAsync(factory, "realestate.sp_workflow_job_complete", new DynamicParameters(new { p_id = id, p_success = success }), ct);
    public async Task<string?> AgentKycStatusAsync(Guid customerId, Guid actor, CancellationToken ct)
    {
        await using var connection = await factory.OpenAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
            "SELECT status FROM realestate.fn_kyc_agent_status(@customerId,@actor)", new { customerId, actor }, cancellationToken: ct));
    }
}
