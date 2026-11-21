using System.Globalization;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.UseCases.Reports;

namespace Bds.Service.RealEstate.Templates;

public static class ReportTemplate
{
    public const string Title = "BÁO CÁO TỔNG QUAN BẤT ĐỘNG SẢN";

    public static IReadOnlyList<(string Heading, string Content)> Build(DashboardResponse report, bool isAdmin) =>
    [
        ("Phạm vi báo cáo",
            $"Từ ngày {report.From:dd/MM/yyyy} đến ngày {report.To:dd/MM/yyyy}\n" +
            $"Dữ liệu: {(isAdmin ? "toàn hệ thống" : "các giao dịch do môi giới phụ trách")}\n" +
            $"Thời điểm lập: {ReportRules.ToLocal(report.GeneratedAt):dd/MM/yyyy HH:mm} (giờ VN)"),
        ($"Tin đăng tạo trong kỳ: {report.TotalListings}", Lines(report.ListingsByStatus, false)),
        ($"Hợp đồng lập trong kỳ: {report.TotalContracts}", Lines(report.ContractsByStatus, true)),
        ("Hợp đồng ký xong trong kỳ", $"Số hợp đồng: {report.SignedContracts}\nTổng giá trị: {Money(report.SignedValue)} VND"),
        ("Hoa hồng phát sinh trong kỳ", Lines(report.CommissionsByStatus, true)),
        ("Tình trạng căn hộ theo dự án (hiện tại)", report.Inventory.Count == 0
            ? "Chưa có dữ liệu."
            : string.Join('\n', report.Inventory.Select(p =>
                $"{p.Code} - {p.Name}: tổng {p.Total} | còn trống {p.Available} | đang giữ {p.Reserved} | đã bán {p.Sold} | đang thuê {p.Rented}"))),
    ];

    private static string Lines(IEnumerable<StatusCountResponse> rows, bool withAmount) =>
        string.Join('\n', rows.Select(r => withAmount ? $"{r.Status}: {r.Count} ({Money(r.Amount)} VND)" : $"{r.Status}: {r.Count}"));

    private static string Money(decimal value) =>
        value.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
}
