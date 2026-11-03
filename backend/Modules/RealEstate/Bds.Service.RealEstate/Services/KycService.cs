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
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Bds.Service.RealEstate.UseCases.Kyc;
using Bds.Service.RealEstate.UseCases.Kyc.Commands;

namespace Bds.Service.RealEstate.Services;

public sealed class KycService(IKycRepository repository, IFileStorage files, ISecretProtector secrets,
    WorkflowDocuments documents, IWorkflowDocumentRepository documentRepository, IConfiguration configuration) : IKycService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public async Task<KycResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct) =>
        KycMapping.ToResponse(await repository.GetByIdAsync(id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound("Không tìm thấy hồ sơ KYC hoặc bạn không có quyền truy cập."));

    public async Task<PagedResult<KycResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct)
    {
        var (rows,total) = await repository.SearchAsync(actor.UserId, actor.IsAdmin, request.Status, request.Keyword,
            new PageOptions(request.Page, request.PageSize, request.SortBy, request.Descending), ct);
        return new(rows.Select(KycMapping.ToResponse).ToList(), request.Page, request.PageSize, total);
    }

    public async Task<KycResponse> SubmitAsync(SubmitKycCommand command, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await command.Document.ReadAsync(chunk, ct)) > 0)
        {
            if (buffer.Length + read > 5 * 1024 * 1024) throw AppException.BusinessRule("Tài liệu không được vượt quá 5 MB.");
            await buffer.WriteAsync(chunk.AsMemory(0, read), ct);
        }
        var data = buffer.ToArray();
        var extension = data.AsSpan().StartsWith("%PDF-"u8) ? ".pdf"
            : data.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10}) ? ".png"
            : data.Length > 3 && data[0] == 255 && data[1] == 216 && data[2] == 255 ? ".jpg" : null;
        var type = extension switch { ".pdf" => "application/pdf", ".png" => "image/png", ".jpg" => "image/jpeg", _ => "" };
        if (extension is null || type != command.ContentType || buffer.Length != command.Length)
            throw AppException.BusinessRule("Nội dung tài liệu không khớp định dạng hoặc dung lượng khai báo.");
        // Encrypt identity documents at rest; the private download route decrypts after authorization.
        var encrypted = Encoding.UTF8.GetBytes(secrets.Protect(Convert.ToBase64String(data)));
        var stored = await files.SaveAsync(new MemoryStream(encrypted), extension, type, false, ct);
        var id = Guid.CreateVersion7();
        var payload = new { encryptedIdentity = secrets.Protect(command.IdentityNumber), documentKey = stored.Key,
            documentType = type, documentHash = stored.Sha256, jobPayload = secrets.Protect(command.IdentityNumber) };
        var committed = false;
        try
        {
            WorkflowRules.EnsureSuccess(await repository.WriteAsync("submit", id, command.Actor.UserId, false, JsonSerializer.Serialize(payload, Json), ct));
            committed = true;
            return await GetAsync(id, command.Actor, ct);
        }
        finally
        {
            if (!committed) await files.DeleteAsync(stored.Key, false, CancellationToken.None);
        }
    }

    public async Task<KycResponse> ReviewKycAsync(Guid id, ReviewKycRequest request, WorkflowActor actor, CancellationToken ct)
    {
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("review", id, actor.UserId, actor.IsAdmin, JsonSerializer.Serialize(request, Json), ct));
        return await GetAsync(id, actor, ct);
    }

    public async Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct)
    {
        var document = await documents.DownloadAsync("kyc", id, actor, ct);
        await using var source = document.Content;
        using var reader = new StreamReader(source);
        var bytes = Convert.FromBase64String(secrets.Unprotect(await reader.ReadToEndAsync(ct)));
        return document with { Content = new MemoryStream(bytes), Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)) };
    }

    public async Task ProcessCallbackAsync(KycCallbackRequest request, string signature, CancellationToken ct)
    {
        var key = configuration["Kyc:CallbackKey"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32 || Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - (double)request.Timestamp) > 300 ||
            request.Status is not ("Approved" or "Rejected" or "Error") || request.Reason.Length > 2000)
            throw AppException.Unauthorized("Callback KYC không hợp lệ hoặc đã hết hạn.");
        var canonical = $"{request.Id:N}|{request.Timestamp}|{request.Status}|{request.Reason}";
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(canonical));
        byte[] supplied;
        try { supplied = Convert.FromHexString(signature); }
        catch (FormatException) { throw AppException.Unauthorized("Chữ ký callback không hợp lệ."); }
        if (!CryptographicOperations.FixedTimeEquals(expected, supplied)) throw AppException.Unauthorized("Chữ ký callback không hợp lệ.");
        WorkflowRules.EnsureSuccess(await repository.WriteAsync("callback", request.Id, Guid.Empty, true, JsonSerializer.Serialize(request, Json), ct));
    }

    public async Task<string> AgentStatusAsync(Guid customerId, WorkflowActor actor, CancellationToken ct) =>
        await documentRepository.AgentKycStatusAsync(customerId, actor.UserId, ct)
        ?? throw AppException.NotFound("Không có giao dịch được phân công hoặc chưa có KYC.");
}
