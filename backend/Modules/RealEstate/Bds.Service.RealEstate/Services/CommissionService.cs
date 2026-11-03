using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Helpers;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.UseCases;
using Bds.Service.RealEstate.UseCases.Commissions;


namespace Bds.Service.RealEstate.Services;

public sealed class CommissionService(ICommissionRepository repository) : ICommissionService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public async Task<CommissionResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct) =>
        CommissionMapping.ToResponse(await repository.GetByIdAsync(id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound("Không tìm thấy bản ghi hoặc bạn không có quyền truy cập."));

    public async Task<PagedResult<CommissionResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var (rows,total) = await repository.SearchAsync(actor.UserId, actor.IsAdmin, request.Status, request.Keyword,
            new PageOptions(request.Page, request.PageSize, request.SortBy, request.Descending), ct);
        return new(rows.Select(CommissionMapping.ToResponse).ToList(), request.Page, request.PageSize, total);
    }
    public async Task<CommissionResponse> ApproveCommissionAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("approve", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<CommissionResponse> PayCommissionAsync(Guid id, WorkflowPaymentRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("pay", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<CommissionResponse> CancelCommissionAsync(Guid id, WorkflowReasonRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("cancel", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
}
