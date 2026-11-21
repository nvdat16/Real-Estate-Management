using System.Text.Json;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Reports;

namespace Bds.Service.RealEstate.UseCases.Exports;

public static class ExportMapping
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static readonly string[] ListingHeaders =
    [
        "Mã tin", "Tiêu đề", "Loại", "Trạng thái", "Giá (VND)", "Mã dự án", "Tên dự án", "Mã căn", "Tỉnh/thành",
        "Quận/huyện", "Môi giới", "Email môi giới", "Ngày tạo (giờ VN)", "Ngày gửi duyệt (giờ VN)", "Ngày duyệt (giờ VN)",
    ];

    public static readonly string[] ContractHeaders =
    [
        "Mã hợp đồng", "Loại", "Trạng thái", "Giá (VND)", "Số tháng thuê", "Giá trị giao dịch (VND)", "Tỷ lệ hoa hồng (%)",
        "Hoa hồng (VND)", "Mã dự án", "Mã căn", "Khách hàng", "Email khách hàng", "Môi giới", "Ngày tạo (giờ VN)", "Ngày ký (giờ VN)",
    ];

    public static readonly string[] CommissionHeaders =
    [
        "Mã hoa hồng", "Mã hợp đồng", "Môi giới", "Email môi giới", "Tỷ lệ (%)", "Giá trị giao dịch (VND)", "Số tiền (VND)",
        "Trạng thái", "Ngày tạo (giờ VN)", "Ngày duyệt (giờ VN)", "Ngày chi (giờ VN)", "Mã giao dịch chi",
    ];

    public static IReadOnlyList<object?> ToRow(ExportListingReadModel x) =>
    [
        x.Id.ToString(), x.Title, x.Type, x.Status, x.Price, x.ProjectCode, x.ProjectName, x.PropertyCode, x.ProvinceName,
        x.DistrictName, x.AgentName, x.AgentEmail, Local(x.CreatedAt), Local(x.SubmittedAt), Local(x.ReviewedAt),
    ];

    public static IReadOnlyList<object?> ToRow(ExportContractReadModel x) =>
    [
        x.Id.ToString(), x.Type, x.Status, x.Price, x.Months, x.TransactionValue, x.CommissionRate, x.CommissionAmount,
        x.ProjectCode, x.PropertyCode, x.CustomerName, x.CustomerEmail, x.AgentName, Local(x.CreatedAt), Local(x.SignedAt),
    ];

    public static IReadOnlyList<object?> ToRow(ExportCommissionReadModel x) =>
    [
        x.Id.ToString(), x.ContractId.ToString(), x.AgentName, x.AgentEmail, x.Rate, x.TransactionValue, x.Amount,
        x.Status, Local(x.CreatedAt), Local(x.ApprovedAt), Local(x.PaidAt), x.PaymentReference,
    ];

    public static ExportFilters Filters(ExportJobReadModel row) =>
        JsonSerializer.Deserialize<ExportFilters>(row.Filters, Json) ?? throw new InvalidOperationException("Export filters are missing.");

    public static ExportJobResponse ToResponse(ExportJobReadModel row)
    {
        var filters = Filters(row);
        return new()
        {
            Id = row.Id,
            Type = row.Type,
            Format = row.Format,
            Status = row.Status,
            From = filters.From,
            To = filters.To,
            FilterStatus = filters.Status,
            RowCount = row.RowCount,
            Truncated = row.Truncated,
            FileName = row.FileName,
            CreatedAt = row.CreatedAt,
            CompletedAt = row.CompletedAt,
        };
    }

    private static DateTime? Local(DateTime? utc) => utc is null ? null : ReportRules.ToLocal(utc.Value);
}
