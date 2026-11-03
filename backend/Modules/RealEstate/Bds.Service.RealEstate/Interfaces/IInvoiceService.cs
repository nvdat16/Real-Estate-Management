using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;


namespace Bds.Service.RealEstate.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceResponse> CreateInvoiceAsync(CreateInvoiceRequest request, WorkflowActor actor, CancellationToken ct);
    Task<InvoiceResponse> UpdateInvoiceAsync(Guid id, UpdateInvoiceRequest request, WorkflowActor actor, CancellationToken ct);
    Task<InvoiceResponse> IssueInvoiceAsync(Guid id, VersionRequest request, WorkflowActor actor, CancellationToken ct);
    Task<InvoiceResponse> RecordInvoicePaymentAsync(Guid id, WorkflowPaymentRequest request, WorkflowActor actor, CancellationToken ct);
    Task<InvoiceResponse> CancelInvoiceAsync(Guid id, WorkflowReasonRequest request, WorkflowActor actor, CancellationToken ct);
    Task<InvoiceResponse> GetAsync(Guid id, WorkflowActor actor, CancellationToken ct);
    Task<PagedResult<InvoiceResponse>> SearchAsync(SearchWorkflowRequest request, WorkflowActor actor, CancellationToken ct);
    Task<PrivateDocument> DownloadAsync(Guid id, WorkflowActor actor, CancellationToken ct);
}
