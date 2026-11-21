using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Results;
using Bds.Service.RealEstate.UseCases.Reports;

namespace Bds.Service.RealEstate.UseCases.Exports;

public static class ExportRules
{
    public const int MaxRows = 50_000;
    public const string NotFoundMessage = "Không tìm thấy yêu cầu xuất dữ liệu hoặc bạn không có quyền truy cập.";
    public static readonly string[] Types = ["listings", "contracts", "commissions", "dashboard"];

    public static string Normalize(string? value) => value?.Trim().ToLowerInvariant() ?? "";

    public static bool IsValidFormat(string type, string format) =>
        type == "dashboard" ? format == "pdf" : format is "xlsx" or "csv";

    public static bool IsValidStatus(string type, string? status) => status is null || type switch
    {
        "listings" => ReportRules.ListingStatuses.Contains(status),
        "contracts" => ReportRules.ContractStatuses.Contains(status),
        "commissions" => ReportRules.CommissionStatuses.Contains(status),
        _ => false,
    };

    public static SpreadsheetFormat SpreadsheetFormatOf(string format) =>
        format == "xlsx" ? SpreadsheetFormat.Xlsx : SpreadsheetFormat.Csv;

    public static string ContentType(string format) => format switch
    {
        "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "csv" => "text/csv",
        _ => "application/pdf",
    };

    public static string FileName(string type, ExportFilters filters, string format) =>
        $"{type}-{filters.From:yyyyMMdd}-{filters.To:yyyyMMdd}.{format}";

    public static void EnsureSuccess(ExportWriteResult result)
    {
        if (result == ExportWriteResult.TooManyPending)
            throw AppException.BusinessRule("Bạn đang có 5 yêu cầu xuất dữ liệu chờ xử lý. Vui lòng thử lại sau.");
    }

    public static void EnsureDownloadable(string status)
    {
        if (status == "Failed")
            throw AppException.BusinessRule("Xuất dữ liệu thất bại sau 3 lần thử. Vui lòng tạo yêu cầu mới.");
        if (status != "Completed")
            throw AppException.Conflict("Tệp đang được tạo. Vui lòng thử lại sau.");
    }
}
