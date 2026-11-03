using System.Security.Cryptography;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;

namespace Bds.Service.RealEstate.Helpers;

public sealed class WorkflowDocuments(IWorkflowDocumentRepository documents, IFileStorage files)
{
    public async Task<PrivateDocument> DownloadAsync(string kind, Guid id, WorkflowActor actor, CancellationToken ct)
    {
        var document = await documents.GetAsync(kind, id, actor.UserId, actor.IsAdmin, ct)
            ?? throw AppException.NotFound("Không tìm thấy tài liệu hoặc bạn không có quyền truy cập.");
        if (document.FileKey is null) throw AppException.Conflict("Tài liệu PDF đang được tạo. Vui lòng thử lại sau.");
        var stream = await files.OpenReadAsync(document.FileKey, false, ct);
        try
        {
            var hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, ct));
            if (hash != document.FileHash) throw AppException.Conflict("Tài liệu không khớp mã kiểm tra toàn vẹn.");
            stream.Position = 0;
            return new(stream, document.ContentType, $"{kind}-{id}{Path.GetExtension(document.FileKey)}", hash);
        }
        catch { await stream.DisposeAsync(); throw; }
    }
}
