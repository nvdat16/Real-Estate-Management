using Bds.Infrastructure.RealEstate.ReadModels;

namespace Bds.Service.RealEstate.Templates;

public static class InvoiceTemplate
{
    public static IReadOnlyList<(string Heading, string Content)> Build(InvoiceReadModel invoice) =>
    [
        ("Thông tin chứng từ", $"Mã hóa đơn: {invoice.Code}\nHợp đồng: {invoice.ContractId}\nNgày phát hành: {invoice.IssuedAt?.AddHours(7):yyyy-MM-dd HH:mm:ss} UTC+7"),
        ("Nội dung", invoice.Description),
        ("Số tiền", $"{invoice.Amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',','.')} VND"),
        ("Ghi chú", "Chứng từ theo dõi nội bộ, không phải hóa đơn điện tử thuế. Trạng thái thanh toán/hủy hiện tại được tra cứu trên hệ thống."),
    ];
}
