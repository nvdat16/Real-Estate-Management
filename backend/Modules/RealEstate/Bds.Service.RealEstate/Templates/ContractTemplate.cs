using System.Text.Json;
using Bds.Infrastructure.RealEstate.ReadModels;

namespace Bds.Service.RealEstate.Templates;

public static class ContractTemplate
{
    private static string Vnd(decimal amount) => amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',','.');

    public static (string Title, IReadOnlyList<(string Heading, string Content)> Sections) Build(ContractReadModel contract)
    {
        using var json = JsonDocument.Parse(contract.ContentSnapshot!);
        var data = json.RootElement;
        string Field(string key) => data.TryGetProperty(key, out var value) ? value.ToString() : "";
        var sections = new List<(string, string)>
        {
            ("Thông tin hợp đồng", $"Mã: {contract.Id}\nPhiên bản: {Field("version")}\nMã nội dung SHA-256: {contract.ContentHash}"),
            ("Bên bán / cho thuê", "Đơn vị kinh doanh bất động sản. Đại diện ký: Quản trị viên của đơn vị."),
            ("Bên mua / thuê", $"Khách hàng: {Field("customerName")}\nEmail: {Field("customerEmail")}"),
            ("Bất động sản và môi giới", $"Mã căn: {Field("propertyCode")}\nMôi giới phụ trách: {Field("agentName")}"),
            ("Giá trị giao dịch", $"Giá {(contract.Type == "Rent" ? "thuê mỗi tháng" : "bán toàn căn")}: {Vnd(contract.Price)} VND\nTổng giá trị: {Vnd(contract.TransactionValue)} VND"),
        };
        if (contract.Type == "Rent")
            sections.Add(("Thời hạn thuê", $"Bắt đầu: {contract.StartDate:yyyy-MM-dd}\nThời hạn: {contract.Months} tháng"));
        sections.Add(("Điều khoản đã chốt", Field("terms")));
        sections.Add(("Hoa hồng", $"Tỷ lệ: {contract.CommissionRate}%\nSố tiền: {Vnd(contract.CommissionAmount)} VND"));
        sections.Add(("Chữ ký điện tử", $"Khách hàng xác nhận bằng tài khoản và OTP: {contract.CustomerSignedAt?.AddHours(7):yyyy-MM-dd HH:mm:ss} UTC+7\nĐại diện đơn vị xác nhận bằng tài khoản và OTP: {contract.AdminSignedAt?.AddHours(7):yyyy-MM-dd HH:mm:ss} UTC+7\nHai chữ ký cùng gắn với phiên bản và mã nội dung nêu trên."));
        return (contract.Type == "Rent" ? "HỢP ĐỒNG THUÊ CĂN HỘ" : "HỢP ĐỒNG MUA BÁN CĂN HỘ", sections);
    }
}
