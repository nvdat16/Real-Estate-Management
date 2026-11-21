using System.Text.Json;
using System.Net;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Service.RealEstate.Helpers;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.Templates;
using Bds.Service.RealEstate.UseCases;
using Hangfire;

namespace Bds.Service.RealEstate.BackgroundJobs;

public sealed class ProcessWorkflowJob(IWorkflowDocumentRepository repository, IKycRepository kycRepository,
    IContractRepository contracts, IInvoiceRepository invoices, IKycProvider provider,
    ISecretProtector secrets, IEmailSender email, IFileStorage files, IPdfRenderer pdf, IExportService exports)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // The durable workflow record schedules at most three retries; Hangfire shows each failed attempt.
    [AutomaticRetry(Attempts = 0)]
    public async Task ExecuteAsync(Guid jobId, CancellationToken ct)
    {
        var job = await repository.GetJobAsync(jobId, ct);
        if (job is null) return;
        try
        {
            switch (job.Kind)
            {
                case "Kyc":
                    var current = await kycRepository.GetByIdAsync(job.ResourceId, Guid.Empty, true, ct);
                    if (current?.Status == "Pending")
                    {
                        var outcome = await provider.VerifyAsync(secrets.Unprotect(job.Payload), ct);
                        WorkflowRules.EnsureSuccess(await kycRepository.WriteAsync("callback", job.ResourceId, Guid.Empty, true,
                            JsonSerializer.Serialize(new { status = outcome.Status, reason = outcome.Reason }, Json), ct));
                    }
                    break;
                case "KycResult":
                    var kyc = await kycRepository.GetByIdAsync(job.ResourceId, Guid.Empty, true, ct)
                        ?? throw new InvalidOperationException();
                    await email.SendAsync(new(kyc.CustomerEmail, "Kết quả KYC - chế độ demo",
                        $"<p>Hồ sơ {kyc.Id}: {WebUtility.HtmlEncode(kyc.Status)}</p><p>{WebUtility.HtmlEncode(kyc.Reason)}</p>"), ct);
                    break;
                case "Otp":
                    var delivery = JsonSerializer.Deserialize<OtpDelivery>(secrets.Unprotect(job.Payload), Json)
                        ?? throw new InvalidOperationException();
                    if (delivery.ExpiresAt > DateTime.UtcNow) await email.SendAsync(delivery.Message, ct);
                    break;
                case "Invitation":
                case "Completed":
                    var contract = await contracts.GetByIdAsync(job.ResourceId, Guid.Empty, true, ct)
                        ?? throw new InvalidOperationException();
                    if (job.Kind == "Invitation" && contract.Status != "PendingSigning") break;
                    await email.SendAsync(new(contract.CustomerEmail, job.Kind == "Invitation" ? "Mời ký hợp đồng" : "Hợp đồng đã hoàn tất",
                        $"<p>Hợp đồng {contract.Id}. Vui lòng đăng nhập để xem nội dung, ký hoặc tải tài liệu.</p>"), ct);
                    break;
                case "ContractPdf":
                    var signed = await contracts.GetByIdAsync(job.ResourceId, Guid.Empty, true, ct) ?? throw new InvalidOperationException();
                    if (signed.Status != "Signed") break;
                    var template = ContractTemplate.Build(signed);
                    await SavePdfAsync("contract", signed.Id, template.Title, template.Sections, ct);
                    break;
                case "InvoicePdf":
                    var invoice = await invoices.GetByIdAsync(job.ResourceId, Guid.Empty, true, ct) ?? throw new InvalidOperationException();
                    await SavePdfAsync("invoice", invoice.Id, "HÓA ĐƠN NỘI BỘ", InvoiceTemplate.Build(invoice), ct);
                    break;
                case "Export":
                    await exports.GenerateAsync(job.ResourceId, ct);
                    break;
                default: throw new InvalidOperationException();
            }
            await repository.CompleteAsync(job.Id, true, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch
        {
            await repository.CompleteAsync(job.Id, false, CancellationToken.None);
            throw new InvalidOperationException("Không thể xử lý tác vụ. Kiểm tra cấu hình hoặc thử lại trên dashboard.");
        }
    }

    private async Task SavePdfAsync(string kind, Guid id, string title, IReadOnlyList<(string Heading, string Content)> sections, CancellationToken ct)
    {
        if ((await repository.GetAsync(kind, id, Guid.Empty, true, ct))?.FileKey is not null) return;
        var bytes = pdf.Render(title, sections);
        var file = await files.SaveAsync(new MemoryStream(bytes), ".pdf", "application/pdf", false, ct);
        if (!await repository.AttachAsync(kind, id, file.Key, file.Sha256, ct))
            await files.DeleteAsync(file.Key, false, ct);
    }
}
