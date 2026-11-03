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
using Bds.Service.RealEstate.UseCases.Contracts;
using System.Security.Cryptography;
using System.Net;

namespace Bds.Service.RealEstate.Services;

public sealed class ContractService(IContractRepository repository, WorkflowDocuments documents, ISecretProtector secrets) : IContractService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public async Task<ContractResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct) =>
        ContractMapping.ToResponse(await repository.GetByIdAsync(id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound("Không tìm thấy bản ghi hoặc bạn không có quyền truy cập."));

    public async Task<PagedResult<ContractResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var (rows,total) = await repository.SearchAsync(actor.UserId, actor.IsAdmin, request.Status, request.Keyword,
            new PageOptions(request.Page, request.PageSize, request.SortBy, request.Descending), ct);
        return new(rows.Select(ContractMapping.ToResponse).ToList(), request.Page, request.PageSize, total);
    }
    public Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct) =>
        documents.DownloadAsync("contract", id, actor, ct);
    public async Task<ContractResponse> CreateContractAsync(CreateContractRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var id = Guid.CreateVersion7();
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("create", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<ContractResponse> UpdateContractAsync(Guid id, UpdateContractRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var existing = await GetAsync(id, actor, ct);
        ValidateTerm(existing.Type, request.Months, request.StartDate);
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("update", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<ContractResponse> SendContractForSigningAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("send", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<ContractResponse> CancelContractAsync(Guid id, WorkflowReasonRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("cancel", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }
    public async Task<ContractResponse> RequestContractOtpAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var contract = await GetAsync(id, actor, ct);
        var otp = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var message = new EmailMessage(actor.Email, "Mã OTP ký hợp đồng",
            $"<p>Hợp đồng {id}</p><p>Mã OTP: <strong>{otp}</strong>. Hết hạn sau 5 phút.</p><p>Mã nội dung: {WebUtility.HtmlEncode(contract.ContentHash)}</p>");
        var payload = new
        {
            request.Version,
            hash = secrets.Hash($"{id:N}|{actor.UserId:N}|{request.Version}|{contract.ContentHash}|{otp}"),
            jobPayload = secrets.Protect(JsonSerializer.Serialize(new OtpDelivery(message, DateTime.UtcNow.AddMinutes(5)), Json)),
        };
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("otp", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(payload, Json), ct));
        return await GetAsync(id, actor, ct);
    }

    public async Task<ContractResponse> SignContractAsync(Guid id, SignContractRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var contract = await GetAsync(id, actor, ct);
        var payload = new { request.Version, hash = secrets.Hash($"{id:N}|{actor.UserId:N}|{request.Version}|{contract.ContentHash}|{request.Otp}") };
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("sign", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(payload, Json), ct));
        return await GetAsync(id, actor, ct);
    }

    public async Task<ContractResponse> ReleaseRentedPropertyAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("release-rental", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }

    private static void ValidateTerm(string type, int? months, DateTime? start)
    {
        if (type == "Sale" && (months.HasValue || start.HasValue) || type == "Rent" && (!months.HasValue || !start.HasValue))
            throw AppException.BusinessRule("Hợp đồng thuê cần ngày bắt đầu và số tháng; hợp đồng bán không có hai trường này.");
    }
}
